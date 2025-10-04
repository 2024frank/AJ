# AR Memory Journal - Unity Project

Welcome to the native Unity project for the AR Memory Journal! This project is the next step after the web-based prototype, designed to be built upon to create a full-fledged AR application for iOS and Android.

## 🚀 Getting Started

### Prerequisites
1.  **Unity Hub** installed.
2.  **Unity Editor (2022.3 LTS or newer)** installed.
3.  **AR Development Packages:** When installing Unity, make sure to include "iOS Build Support" and/or "Android Build Support" with the "OpenJDK" and "Android SDK & NDK Tools" sub-modules.
4.  A **Google Gemini API Key**.

### Setup Instructions
1.  **Download:** Place all the files from this project into a new folder on your Mac (e.g., `~/Projects/ARMemoryJournal`).
2.  **Open in Unity Hub:**
    *   Open Unity Hub.
    *   Click the "Open" button.
    *   Navigate to the folder you created and select it.
3.  **Install Packages:** Unity will automatically read the `Packages/manifest.json` file and install the required packages (like AR Foundation, ARKit, ARCore, and Newtonsoft Json). This might take a few minutes.
4.  **Add API Key:**
    *   Once the project is open, find the `AppManager` GameObject in the Hierarchy view (inside the `MainScene`).
    *   In the Inspector window, you will see the `App Manager (Script)` component.
    *   Paste your Gemini API Key into the `Gemini Api Key` field.
5.  **Open the Main Scene:**
    *   In the Project window, navigate to `Assets/Scenes/`.
    *   Double-click `MainScene.unity` to open it.

You are now ready to start developing and testing in the Unity Editor!

---

## 📂 Project Structure

-   **/Assets/Scenes/**: Contains the main application scene (`MainScene.unity`).
-   **/Assets/Scripts/**: All the C# source code for the application.
    -   `Data/`: Contains data structures like `Memory.cs`.
    -   `Managers/`: Core controller scripts like `AppManager.cs`.
    -   `Services/`: Scripts for communicating with external APIs like `GeminiService.cs`.
    -   `UI/`: Scripts that control UI elements like `MemoryPin.cs` and `UIManager.cs`.
    -   `AR/`: Scripts for handling AR-specific interactions like `ARController.cs`.
-   **/Assets/Prefabs/**: This is where you will create your reusable GameObjects. The C# scripts are ready, but you will need to create the prefabs themselves in the Unity Editor.
    -   **MemoryPin:** Create a 3D object (like a sphere or a custom model), attach the `MemoryPin.cs` script, and save it as a prefab.
    -   **MemoryCard:** Create a UI Panel with Text and Image elements, attach the `MemoryCard.cs` script, and save it as a prefab.
-   **/Packages/manifest.json**: Defines the project's package dependencies.

---

## 📱 How AR Plane Detection Works

Uses **plane detection**: the phone camera + ARKit (on iOS) or ARCore (on Android) detects flat surfaces (like a table or floor).

Tracks your phone's movement in 3D space using **SLAM** (Simultaneous Localization and Mapping).

When you tap on the screen, it places a virtual **anchor point** in 3D space.

As you move and tap again, it calculates the distance between the two anchors and shows the measurement.

### 🛠 How You Can Build It

#### Option 1: iOS (ARKit)
- Use Apple's ARKit SDK (built-in with Xcode).
- APIs like `ARPlaneAnchor` + `simd_distance` can calculate the real-world distance between two points.
- Easy if you're targeting iOS only.

#### Option 2: Android (ARCore)
- Use Google's ARCore SDK.
- Similar to ARKit, you can detect surfaces and calculate distances between anchors.

#### Option 3: Cross-platform (Unity + AR Foundation)
- Build once, deploy to iOS and Android.
- Place anchors where the user taps, then compute the 3D distance.
- More setup, but works everywhere.

#### Option 4: WebAR (Simpler Demo)
- Harder to get precise measurements because browsers don't give the same level of camera calibration as ARKit/ARCore.
- But you could fake a simpler version (e.g., measure relative size using markers like QR codes).

### ⚡ Hackathon Quick Start

1. Start with **ARCore (Android)** since you said you want Android.
2. Use the ARCore sample "AR Measure" app (Google has an open example).
3. Customize it: add your own UI (save notes, share measurement, etc).
4. If you want iOS too → later add ARKit or wrap with Unity AR Foundation.

---

## 🛠️ Next Steps: Building True AR

This project provides the foundation. Your next task is to implement the true AR world-tracking features.

1.  **Implement AR Raycasting:** In `ARController.cs`, use `ARRaycastManager` to detect real-world surfaces. When a user taps the screen, you will fire a raycast. If it hits a detected plane (like the floor or a wall), you'll get a 3D point in space.
2.  **Create AR Anchors:** Use the `ARAnchorManager` to create a persistent `ARAnchor` at the 3D point from your raycast. This is the key to making objects "stick" in the real world.
3.  **Instantiate Pins on Anchors:** Instead of placing pins at 2D screen coordinates, you will instantiate your `MemoryPin` prefab at the position of the newly created `ARAnchor`.
4.  **Save/Load Anchors:** For the memories to be persistent, you'll need to save the unique identifier of each `ARAnchor` to your backend along with the memory data. When another user opens the app, you'll fetch the data and try to resolve those anchors in their environment. (This is an advanced feature often requiring a Cloud Anchor service).

---

## ✨ **NEW: Enhanced Features Implemented!**

### 🎯 Persistent Anchor Tracking
Unlike iPhone's Measure app that forgets measurements, this AR Memory Journal **remembers ALL anchored memories** as you explore!

**Key Features:**
- **Unlimited memory pins** tracked simultaneously
- **Smart visibility system** - pins adapt based on distance:
  - Close (0-10m): Full size, interactive
  - Medium (10-50m): Distant mode with blue color & distance label
  - Far (50m+): Hidden for performance, reappear when close
- **Memory Explorer UI** - List view showing all memories with live distances
- **Persistent tracking** - Return to any location and pins are still there!

**Perfect for:**
- Campus tours with multiple memory spots
- Home memory mapping
- Museum/gallery personal annotations
- Any location-based memory collection

See `ENHANCED_FEATURES.md` and `WHATS_DIFFERENT.md` for complete details!

---

Good luck, and have fun building!
