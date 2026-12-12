from pathlib import Path
import shutil
import subprocess
import zipfile

root = Path(__file__).resolve().parent
project = root.parents[1]
android_jar = Path(r"R:\.tools\UnityEditors\2022.3.62f3c1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platforms\android-34\android.jar")
classes = root / "classes"
if classes.exists():
    shutil.rmtree(classes)
classes.mkdir(parents=True)
sources = [str((root / "src/com/shiguang/html/HtmlSurface.java"))]
subprocess.run([
    "javac", "-source", "1.8", "-target", "1.8", "-encoding", "UTF-8",
    "-classpath", str(android_jar), "-d", str(classes), *sources
], check=True)
jar_path = root / "classes.jar"
subprocess.run(["jar", "cf", str(jar_path), "-C", str(classes), "."], check=True)
out = project / "Assets/Plugins/Android/ShiguangHtml.aar"
out.parent.mkdir(parents=True, exist_ok=True)
with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as aar:
    aar.write(root / "AndroidManifest.xml", "AndroidManifest.xml")
    aar.write(jar_path, "classes.jar")
print(out)
