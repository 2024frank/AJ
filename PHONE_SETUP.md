# 📱 Setting Up Your Phone for AR Memory Journal

## Before You Build

### For iPhone Users:

1. **Check Device Compatibility**
   - iPhone 6S or newer required (A9 chip minimum)
   - iOS 11.0 or later
   - [Check ARKit compatibility](https://www.apple.com/ios/augmented-reality/)

2. **Install Xcode** (if not already installed)
   ```bash
   # Download from Mac App Store or
   xcode-select --install
   ```

3. **Apple Developer Account**
   - Free account works for personal testing
   - Sign in to Xcode with your Apple ID
   - Go to Xcode > Preferences > Accounts > + > Add Apple ID

4. **Enable Developer Mode on iPhone**
   - Settings → Privacy & Security → Developer Mode → ON
   - Restart your iPhone

### For Android Users:

1. **Check Device Compatibility**
   - Check if your device supports ARCore:
   - https://developers.google.com/ar/devices
   - Android 7.0 (API Level 24) or higher

2. **Enable Developer Mode**
   ```
   Settings → About Phone → Tap "Build Number" 7 times
   ```

3. **Enable USB Debugging**
   ```
   Settings → Developer Options → USB Debugging → ON
   ```

4. **Install ADB** (Android Debug Bridge)
   ```bash
   # On Mac with Homebrew
   brew install android-platform-tools
   
   # Verify installation
   adb version
   ```

5. **Connect Phone & Authorize**
   - Connect via USB cable
   - When prompted on phone, tap "Allow USB debugging"
   - Verify connection: `adb devices`

---

## Building the App

### Quick Build (Recommended)

```bash
# For iPhone
./build.sh ios

# For Android
./build.sh android
```

### Manual Build via Unity Editor

1. **Open Unity Hub**
   ```bash
   open -a "Unity Hub"
   ```

2. **Open Project**
   - Click "Open"
   - Select this folder

3. **Wait for Import** (first time takes 5-10 minutes)

4. **Add Gemini API Key**
   - Open `Assets/Scenes/MainScene.unity`
   - Select `AppManager` in Hierarchy
   - Paste your API key in Inspector

5. **Build Settings**
   - File → Build Settings
   - Select Platform (iOS or Android)
   - Click "Switch Platform" if needed
   - Click "Build" or "Build And Run"

---

## Installing on Your Phone

### iPhone:

1. After build completes, open the Xcode project:
   ```bash
   open "Builds/iOS/Unity-iPhone.xcodeproj"
   ```

2. In Xcode:
   - Select your iPhone from device dropdown
   - Click ▶️ Run button
   - First time: Xcode will handle code signing

3. On iPhone (first time):
   - Settings → General → VPN & Device Management
   - Trust your developer certificate

### Android:

1. Install via ADB:
   ```bash
   adb install -r Builds/ARMemoryJournal.apk
   ```

2. Or manually:
   - Copy `Builds/ARMemoryJournal.apk` to your phone
   - Open file manager, tap the APK
   - Tap "Install"

---

## First Run

1. **Grant Permissions**
   - Camera access: Required for AR
   - Location access: Optional (for geo-tagging memories)

2. **Test AR**
   - Point camera at a flat surface (table, floor)
   - Move phone slowly in circular motion
   - Wait for AR to detect the surface (you'll see visualization)
   - Tap anywhere to place your first memory pin!

3. **Create Memory**
   - Tap a placed pin to edit
   - Add title and description
   - Save

4. **AI Enhancement**
   - If Gemini API key is set, descriptions get auto-enhanced
   - Otherwise, manual descriptions work fine

---

## Troubleshooting

### "Build Failed"

**Check Unity Console:**
- Window → General → Console
- Look for red errors
- Common issues:
  - Missing API key (warning, not critical)
  - Android SDK not found
  - iOS signing issues

**Fix Android SDK:**
```bash
# Unity → Preferences → External Tools
# Set Android SDK path to:
~/Library/Android/sdk
```

**Fix iOS Signing:**
- Xcode → Project Settings → Signing & Capabilities
- Select your Team
- Enable "Automatically manage signing"

### "AR Not Working"

**No Surface Detection:**
- Ensure good lighting
- Use textured surfaces (not plain white/black)
- Move phone slowly
- ARKit/ARCore need visual features to track

**App Crashes:**
- Check phone compatibility
- View device logs:
  ```bash
  # iOS
  # Xcode → Window → Devices and Simulators → View Device Logs
  
  # Android
  adb logcat | grep Unity
  ```

### "Can't Install on Phone"

**iPhone:**
- Free accounts limited to 3 apps
- Certificates expire after 7 days
- Need to rebuild weekly

**Android:**
- Enable "Install from Unknown Sources"
- Settings → Security → Unknown Sources → ON

---

## Quick Reference Commands

```bash
# Build for Android
./build.sh android

# Build for iOS
./build.sh ios

# Install Android APK
adb install -r Builds/ARMemoryJournal.apk

# Check connected devices
adb devices                    # Android
xcrun xctrace list devices     # iOS

# View logs
adb logcat | grep Unity        # Android
# iOS: Use Xcode Console

# Uninstall from Android
adb uninstall com.yourname.armemoryjournal
```

---

## Next Steps

Once it's working:
- Customize the pin appearance (Edit `MemoryPin` prefab)
- Add photo capture
- Implement cloud sync
- Add social sharing

Happy building! 🚀

