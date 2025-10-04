# Building & Testing AR Memory Journal on Your Phone

## Prerequisites Check

### For iOS (iPhone):
- ✅ Mac with Xcode installed
- ✅ Apple Developer account (free or paid)
- ✅ iPhone with iOS 11+ (for ARKit)
- ✅ Lightning/USB-C cable to connect phone

### For Android:
- ✅ Android Studio installed
- ✅ Android phone with ARCore support ([check compatibility](https://developers.google.com/ar/devices))
- ✅ USB cable to connect phone
- ✅ Enable Developer Mode on phone

---

## Setup Steps

### 1. Open Project in Unity Hub

```bash
# Open Unity Hub (GUI application)
open -a "Unity Hub"
```

In Unity Hub:
1. Click "Open" → Select this folder
2. Unity will import packages (5-10 minutes first time)

### 2. Configure Build Settings

**For iOS:**
```
File → Build Settings
- Platform: iOS
- Click "Switch Platform"
- Player Settings:
  - Bundle Identifier: com.yourname.armemoryjournal
  - Minimum iOS Version: 11.0
  - Camera Usage Description: "AR Memory Journal needs camera for AR"
  - Location Usage Description: "AR Memory Journal uses location for memories"
```

**For Android:**
```
File → Build Settings
- Platform: Android
- Click "Switch Platform"  
- Player Settings:
  - Package Name: com.yourname.armemoryjournal
  - Minimum API Level: 24 (Android 7.0)
  - Install Location: Auto
  - ARCore Required: checked
```

### 3. Add Gemini API Key

1. Find `AppManager` in Hierarchy
2. Inspector → App Manager Script
3. Paste your Gemini API key

### 4. Build and Run

**For iOS:**
1. File → Build Settings → Build
2. Save as "iOS-Build"
3. Open the generated Xcode project
4. Connect iPhone
5. Select your device in Xcode
6. Click Run ▶️

**For Android:**
1. Connect Android phone via USB
2. Enable "USB Debugging" on phone
3. File → Build Settings
4. Select "Build And Run"
5. Save as "ARMemoryJournal.apk"
6. App will install and launch automatically

---

## Testing AR Features

Once on your phone:

1. **Grant Permissions:** Camera & Location access
2. **Find a flat surface:** Table or floor
3. **Move phone slowly:** Let AR detect the plane
4. **Tap to place memory pin:** Create your first AR memory
5. **Move around:** The pin should stay anchored in 3D space

---

## Troubleshooting

### "Build Failed"
- Check that all .placeholder files were removed
- Verify all required packages installed
- Check Console for specific errors

### "AR not working"
- iOS: ARKit requires A9 chip or newer (iPhone 6S+)
- Android: Check [ARCore device list](https://developers.google.com/ar/devices)
- Ensure good lighting and textured surfaces

### "App crashes on launch"
- Check API key is set
- Verify camera permissions granted
- Look at device logs (Xcode or Android Studio)

---

## Quick WebAR Alternative

If Unity build is too complex, you can test a simpler WebAR version:

```bash
npm install
npm run dev
```

Open on your phone's browser (requires HTTPS for camera access)

