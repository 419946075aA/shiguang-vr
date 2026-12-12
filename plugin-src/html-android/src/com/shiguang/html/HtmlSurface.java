package com.shiguang.html;

import android.app.Activity;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Picture;
import android.graphics.drawable.PictureDrawable;
import android.os.Handler;
import android.os.Looper;
import android.os.SystemClock;
import android.util.Log;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.webkit.JavascriptInterface;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceRequest;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;
import android.widget.FrameLayout;

import java.io.ByteArrayOutputStream;
import java.io.FileOutputStream;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicReference;

public final class HtmlSurface {
    private static final String TAG = "SHIGUANG_HTML";
    private final Activity activity;
    private final Handler mainHandler;
    private final int width;
    private final int height;
    private WebView webView;
    private FrameLayout container;
    private volatile Picture latestPicture;

    public HtmlSurface(Activity activity, int width, int height) {
        this.activity = activity;
        this.width = Math.max(64, width);
        this.height = Math.max(64, height);
        this.mainHandler = new Handler(Looper.getMainLooper());
        runSync(() -> {
            container = new FrameLayout(activity);
            container.setLayoutParams(new ViewGroup.LayoutParams(this.width, this.height));
            container.setVisibility(View.VISIBLE);
            container.setX(0.0f);
            container.setAlpha(0.01f);
            activity.addContentView(container, new ViewGroup.LayoutParams(this.width, this.height));
            webView = new WebView(activity);
            webView.setLayoutParams(new FrameLayout.LayoutParams(this.width, this.height));
            webView.setLayerType(View.LAYER_TYPE_SOFTWARE, null);
            webView.setBackgroundColor(Color.WHITE);
            WebSettings settings = webView.getSettings();
            settings.setJavaScriptEnabled(true);
            settings.setDomStorageEnabled(true);
            settings.setAllowFileAccess(true);
            settings.setAllowContentAccess(true);
            settings.setBuiltInZoomControls(false);
            settings.setDisplayZoomControls(false);
            settings.setLoadWithOverviewMode(true);
            settings.setUseWideViewPort(true);
            webView.setWebChromeClient(new WebChromeClient());
            webView.addJavascriptInterface(new Bridge(), "ShiguangBridge");
            webView.setPictureListener((view, picture) -> latestPicture = new Picture(picture));
            webView.setWebViewClient(new WebViewClient() {
                @Override
                public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
                    String url = request.getUrl().toString();
                    if (url.startsWith("javascript:")) return false;
                    return !url.startsWith("file:///android_asset/");
                }
            });
            container.addView(webView);
            Log.i(TAG, "NATIVE_CREATE " + this.width + "x" + this.height);
        });
    }

    public void loadUrl(final String url) {
        runSync(() -> {
            if (url == null || !url.startsWith("file:///android_asset/")) {
                Log.e(TAG, "BLOCKED_URL " + url);
                return;
            }
            webView.loadUrl(url);
            Log.i(TAG, "NATIVE_LOAD " + url);
        });
    }

    public void loadHtml(final String html, final String baseUrl) {
        runSync(() -> webView.loadDataWithBaseURL(baseUrl, html, "text/html", "UTF-8", null));
    }

    public void reload() {
        runSync(() -> webView.reload());
    }

    public void touch(final int action, final float x, final float y) {
        mainHandler.post(() -> {
            long now = SystemClock.uptimeMillis();
            MotionEvent event = MotionEvent.obtain(now, now, action, x, y, 0);
            webView.onTouchEvent(event);
            event.recycle();
        });
    }

    public void touchCss(final float x, final float y) {
        mainHandler.post(() -> {
            float scale = webView.getScale();
            long now = SystemClock.uptimeMillis();
            MotionEvent down = MotionEvent.obtain(now, now, MotionEvent.ACTION_DOWN, x * scale, y * scale, 0);
            webView.onTouchEvent(down);
            down.recycle();
            MotionEvent up = MotionEvent.obtain(now, now, MotionEvent.ACTION_UP, x * scale, y * scale, 0);
            webView.onTouchEvent(up);
            up.recycle();
            Log.i(TAG, "NATIVE_TOUCH_CSS " + x + "," + y + " scale=" + scale);
        });
    }

    private int captureSequence;

    public byte[] capture() {
        final AtomicReference<byte[]> result = new AtomicReference<>(new byte[0]);
        runSync(() -> {
            try {
                captureSequence++;
                Log.i(TAG, "NATIVE_CAPTURE_BEGIN " + captureSequence);
                if (latestPicture == null) return;
                Bitmap bitmap = Bitmap.createBitmap(width, height, Bitmap.Config.ARGB_8888);
                new PictureDrawable(latestPicture).draw(new Canvas(bitmap));
                ByteArrayOutputStream output = new ByteArrayOutputStream();
                bitmap.compress(Bitmap.CompressFormat.JPEG, 88, output);
                result.set(output.toByteArray());
                bitmap.recycle();
                Log.i(TAG, "NATIVE_CAPTURE_END " + captureSequence);
            } catch (Throwable error) {
                Log.e(TAG, "CAPTURE_FAILED", error);
            }
        });
        return result.get();
    }

    public boolean saveCapture(final String path) {
        try {
            byte[] bytes = capture();
            FileOutputStream output = new FileOutputStream(path);
            output.write(bytes);
            output.close();
            Log.i(TAG, "NATIVE_SAVE " + path);
            return true;
        } catch (Throwable error) {
            Log.e(TAG, "SAVE_FAILED", error);
            return false;
        }
    }

    private final AtomicReference<String> javascriptResult = new AtomicReference<>("");

    public void evaluateJavascript(final String script) {
        mainHandler.post(() -> webView.loadUrl("javascript:" + script));
    }

    public String getJavascriptResult() {
        return javascriptResult.get();
    }

    public final class Bridge {
        @JavascriptInterface
        public void report(final String value) {
            javascriptResult.set(value == null ? "" : value);
        }
    }

    public void destroy() {
        runSync(() -> {
            if (webView != null) {
                webView.stopLoading();
                webView.setWebChromeClient(null);
                webView.setWebViewClient(null);
                webView.destroy();
                webView = null;
            }
            if (container != null) {
                container.removeAllViews();
                ViewGroup parent = (ViewGroup) container.getParent();
                if (parent != null) parent.removeView(container);
                container = null;
            }
            Log.i(TAG, "NATIVE_DESTROY");
        });
    }

    private void runSync(final Runnable runnable) {
        if (Looper.myLooper() == Looper.getMainLooper()) {
            runnable.run();
            return;
        }
        final CountDownLatch latch = new CountDownLatch(1);
        mainHandler.post(() -> {
            try {
                runnable.run();
            } catch (Throwable error) {
                Log.e(TAG, "UI_THREAD_FAILED", error);
            } finally {
                latch.countDown();
            }
        });
        try {
            latch.await(3, TimeUnit.SECONDS);
        } catch (InterruptedException error) {
            Thread.currentThread().interrupt();
        }
    }
}
