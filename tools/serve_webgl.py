"""Local WebGL smoke-test server that sends Brotli assets with Unity's required headers."""
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import mimetypes

root = Path(__file__).resolve().parents[1] / "Space Run" / "Builds" / "WebGL"
if not (root / "index.html").exists():
    raise SystemExit("Build the WebGL game before starting the local server.")


class UnityHandler(SimpleHTTPRequestHandler):
    def guess_type(self, path):
        if path.endswith(".br"):
            return mimetypes.guess_type(path[:-3])[0] or "application/octet-stream"
        return super().guess_type(path)

    def end_headers(self):
        if self.path.split("?", 1)[0].endswith(".br"):
            self.send_header("Content-Encoding", "br")
        super().end_headers()


server = ThreadingHTTPServer(("127.0.0.1", 8765), partial(UnityHandler, directory=str(root)))
print("Open http://127.0.0.1:8765/ to test the browser build", flush=True)
server.serve_forever()
