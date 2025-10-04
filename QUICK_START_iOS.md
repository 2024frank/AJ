# 🚀 Quick Start: Build for iPhone 16 Pro

## Step 1: Open Unity Hub

```bash
open -a "Unity Hub"
```

## Step 2: Open the Project

1. In Unity Hub, click **"Open"**
2. Navigate to this folder:
   ```
   /Users/fka/Downloads/ar-memory-journal (2)
   ```
3. Select the folder and click **"Open"**
4. Wait for Unity to import packages (5-10 minutes first time)

## Step 3: Create the AR Scene

Once Unity opens:

1. **Create Main Scene:**
   - File → New Scene
   - Choose "3D (Built-In Render Pipeline)"
   - File → Save As → `Assets/Scenes/MainScene.unity`

2. **Set up AR Session:**
   - In Hierarchy, right-click → XR → AR Session
   - Right-click → XR → XR Origin (Mobile AR)

3. **Add AR Components:**
   - Select "XR Origin" in Hierarchy
   - In Inspector, click "Add Component"
   - Add: `AR Raycast Manager`
   - Add: `AR Plane Manager`
   - Add: `AR Anchor Manager`

4. **Create AppManager:**
   - In Hierarchy, right-click → Create Empty
   - Rename to "AppManager"
   - In Inspector, click "Add Component"
   - Search for "App Manager" script and add it
   - **IMPORTANT:** Paste your Gemini API key in the "Gemini Api Key" field
     (If you don't have one, leave it empty - app will still work)

5. **Create ARController:**
   - Select "XR Origin" in Hierarchy
   - In Inspector, click "Add Component"
   - Search for "AR Controller" script and add it
   - Drag "XR Origin" from Hierarchy to the "Raycast Manager" field
   - Configure the component fields by dragging:
     - AR Raycast Manager → XR Origin's AR Raycast Manager
     - AR Plane Manager → XR Origin's AR Plane Manager
     - AR Anchor Manager → XR Origin's AR Anchor Manager
     - AR Camera → Main Camera

6. **Create Memory Pin Prefab:**
   - In Hierarchy, right-click → 3D Object → Sphere
   - Rename to "MemoryPin"
   - Scale it down: Set Transform Scale to (0.1, 0.1, 0.1)
   - Add the Memory Pin script component
   - Drag from Hierarchy to Assets/Prefabs folder to create prefab
   - Delete from Hierarchy

7. **Link Pin Prefab:**
   - Select "XR Origin" in Hierarchy
   - In the "AR Controller" component
   - Drag the MemoryPin prefab from Assets/Prefabs to "Memory Pin Prefab" field

8. **Save Scene:**
   - File → Save (Cmd+S)

## Step 4: Configure iOS Build Settings

1. **Open Build Settings:**
   - File → Build Settings

2. **Add Scene:**
   - Click "Add Open Scenes" (to add MainScene)

3. **Switch to iOS:**
   - Select "iOS" in Platform list
   - Click "Switch Platform" (wait a few minutes)

4. **Player Settings:**
   - Click "Player Settings" button
   - In Inspector panel:
     - **Company Name:** Your name
     - **Product Name:** AR Memory Journal
     - **Bundle Identifier:** `com.yourname.armemoryjournal`
       (use your actual name, no spaces, lowercase)

5. **iOS Settings:**
   - Scroll down to "iOS" tab settings:
     - **Target minimum iOS Version:** 11.0
     - **Camera Usage Description:** "AR Memory Journal needs camera for AR features"
     - **Location Usage Description:** "To tag memories with location"
     - **Architecture:** ARM64
     - **Requires ARKit support:** ✓ (checked)

6. **Close Player Settings**

## Step 5: Build for iOS

1. In Build Settings window:
   - Click "Build"
   - Choose location: Create folder "Builds" and save as "iOS"
   - Click "Save" and wait (5-10 minutes)

2. Unity will create the Xcode project

## Step 6: Open in Xcode

When build completes:

```bash
open "Builds/iOS/Unity-iPhone.xcodeproj"
```

Or manually:
- Navigate to your Builds/iOS folder
- Double-click `Unity-iPhone.xcodeproj`

## Step 7: Deploy to iPhone 16 Pro

1. **Connect iPhone:**
   - Connect your iPhone 16 Pro via USB-C cable

2. **Trust Computer:**
   - On iPhone: tap "Trust This Computer"

3. **In Xcode:**
   - Top bar: Select "Unity-iPhone" scheme
   - Device dropdown: Select your "iPhone 16 Pro"

4. **Code Signing:**
   - Click on "Unity-iPhone" project in left sidebar
   - Select "Unity-iPhone" target
   - Go to "Signing & Capabilities" tab
   - **Team:** Select your Apple ID
   - ✓ Check "Automatically manage signing"
   - Xcode will handle the rest

5. **Build and Run:**
   - Click the ▶️ Play button (or Cmd+R)
   - Xcode will build, install, and launch on your iPhone

6. **On iPhone (First Time Only):**
   - Settings → General → VPN & Device Management
   - Find your developer profile
   - Tap "Trust [Your Name]"

## Step 8: Test the AR App!

1. **Grant Permissions:**
   - Allow Camera access
   - Allow Location access (optional)

2. **Test AR:**
   - Point camera at a table or floor
   - Move phone in a circular motion slowly
   - Wait for AR to detect the surface (you'll see a grid)
   - **Tap anywhere** to place a memory pin!
   - Tap the pin to add title/description

3. **Test Persistent Anchors (NEW!):**
   - Place 2-3 memory pins in different locations
   - **Walk away 10-15 meters**
   - Notice pins get smaller and turn blue (distant mode)
   - **Walk back** - pins are still there!
   - Console shows: "📍 Total anchors tracked: 3"

4. **Walk around** - all pins stay anchored in 3D space!
   - Unlike iPhone's ruler app, this remembers ALL locations
   - Check Explorer panel (if enabled) to see all memories with distances

---

## Troubleshooting

### "Scene not found" error
- Make sure you saved MainScene.unity in Assets/Scenes/
- Make sure you added it to Build Settings

### Xcode signing error
- Use your personal Apple ID (free account works)
- Bundle ID must be unique (change "yourname" to your actual name)

### AR not working
- iPhone 16 Pro has the best AR capabilities, should work great
- Ensure good lighting
- Use textured surfaces (not plain white walls)

### App crashes
- Check Console in Xcode for error messages
- Verify API key is correct (or left empty)

---

## 🎉 Success!

Once it's working, you can:
- Place multiple memory pins
- Walk around and see them stay in 3D space
- Edit memories by tapping pins
- Try the AI enhancement (if you added API key)

Enjoy your AR Memory Journal on your iPhone 16 Pro! 📱✨

