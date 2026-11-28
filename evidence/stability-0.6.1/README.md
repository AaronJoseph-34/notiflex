# 0.6.1 stability evidence

- `unity-tests.json`: all 20 Unity MCP EditMode test groups passed, including four new stability/depth/fusion groups.
- `build-summary.json` and `build-warnings.txt`: successful ARM64 Android development build, zero errors, 51 warnings. Warnings include external SDK/API deprecations, compatibility recommendations and inference shader warnings; they are retained rather than called a warning-free build.
- `package-checks.json`, APK badging/permissions/signature: version 0.6.1/code 7, launchable activity, ARM64, v2 signature, prior certificate match and required permissions.
- `model-package-comparison.json`: unchanged detector/VAD/speaker model source files and model payloads; the two Unity serialization type-index fields differ after introducing a runtime class. The actual bundled model execution/reference tests also pass.
- `source-and-artifact-sha256.json`: source/configuration and APK hashes. The matching source-only isolated project restored pinned packages and used the existing local Unity MCP headless bridge; old Library caches were not copied.
- `hardware-install.json`: successful Quest upgrade installation.
- `preceding-060-hardware-aggregate.json`: redacted aggregate from the trial that exposed flicker and insufficient Conversation support.
- `hardware-aggregate.json`: operator reported steady small cues and no chime. Conversation did not settle; the follow-up was canceled. See [bounded hardware results](../../docs/HARDWARE-TEST-0.6.1.md).

Raw headset spatial/interaction logs remain outside the public repository. No captured frames, audio recordings or speaker embeddings are included here. These evidence files do not establish sustained frame rate, universal recognition or measured human engagement benefits.
