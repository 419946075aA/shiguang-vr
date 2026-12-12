# HtmlPanel · Unity / PICO 本地 HTML 面板

## 1. 用途

在 Unity 世界空间面板中显示并操作真实 HTML，不再为每章生成截图与热点。

- Android / PICO：使用系统 WebView 渲染真实页面，支持 JavaScript、按钮、滚动和本地存储。
- Unity 编辑器：显示同目录的预览图，不执行 Android WebView。
- 完全离线：只允许 `file:///android_asset/` 与 `javascript:`，外部 URL 会被拦截；不添加 INTERNET 权限。

## 2. 导入 HTML

把入口文件及依赖放到：

```text
Assets/StreamingAssets/html/<章节名>/index.html
Assets/StreamingAssets/html/<章节名>/style.css
Assets/StreamingAssets/html/<章节名>/script.js
Assets/StreamingAssets/html/<章节名>/assets/...
```

示例：

```text
Assets/StreamingAssets/html/demo/index.html
```

在 `HtmlPanel` 的 `relativeUrl` 中填写：

```text
demo/index.html
```

`pixelWidth / pixelHeight` 是 WebView 的渲染分辨率，不是 Unity 面板物理尺寸。演示使用 540×960、3 FPS。普通文字面板建议从 540×960、3–6 FPS 开始，避免高频离屏截图造成压力。

## 3. Unity 挂接

需要一个 World Space Canvas、一个铺满面板的 `RawImage` 和 `BoxCollider`：

1. 将 `HtmlPanel` 添加到面板对象。
2. `target` 指向 `RawImage`。
3. `relativeUrl` 指向 HTML 入口。
4. `editorPreviewResource` 指向编辑器预览图，例如 `Html/demo`。
5. 确保 Collider 覆盖面板。

组件复用项目现有 `IVRPointerTarget / IVRDragTarget`，按下、移动、松开会映射为 WebView 触摸。

## 4. C# API

```csharp
HtmlPanel panel = GetComponent<HtmlPanel>();

panel.Load("demo/index.html");
panel.Reload();
panel.LoadHtml("<html><body>离线内容</body></html>");

string json = panel.GetJavascriptResult();
```

`GetJavascriptResult()` 返回网页最近一次通过桥接上报的字符串。

## 5. HTML 向 Unity 上报

页面中调用：

```javascript
if (window.ShiguangBridge) {
  ShiguangBridge.report(JSON.stringify({
    type: "choice",
    id: "graduation-photo",
    value: "keep"
  }));
}
```

不要依赖同步 `loadUrl("javascript:...")` 或 `evaluateJavascript` 获取结果。PICO 上这些调用可能阻塞。正式交互使用 `ShiguangBridge.report()`。

## 6. 演示与验收

- 演示场景：`Assets/Scenes/HtmlDemo.unity`
- 启动参数：`--es shiguang_autoplay html`
- 演示页面：`Assets/StreamingAssets/html/demo/index.html`
- 原生插件：`Assets/Plugins/Android/ShiguangHtml.aar`
- 插件源码：`plugin-src/html-android/`

实机日志验证：

```text
SHIGUANG_HTML_READY demo/index.html 540x960
SHIGUANG_HTML_TOUCH_STATE {"count":0,"theme":"dark","messages":[]}
SHIGUANG_HTML_AFTER_CSS_TOUCH {"count":1,"theme":"dark","messages":["第 1 次点击已收到"]}
SHIGUANG_DEBUG_COMPLETE html
```

## 7. 重新编译原生插件

先建立 R: 映射，再执行：

```bash
python plugin-src/html-android/build.py
```

然后使用 `Shiguang.Editor.ShiguangSetup.BuildAll` 构建 APK。

## 8. 当前限制

- 这是面向 UI 的低刷新率面板，不适合 60/90 FPS 网页游戏、视频或复杂 WebGL。
- 编辑器不是实时 WebView；最终交互必须在 Android/PICO 验证。
- 文件访问限于 APK 内资源；不用于远程页面或在线服务。
- 页面字体、响应式布局与触摸区域仍需按实际面板尺寸检查。
