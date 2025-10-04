#!/bin/bash

# Interactive AR Memory Journal Setup & Build Script

set -e

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
MAGENTA='\033[0;35m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

clear

echo -e "${CYAN}"
echo "╔════════════════════════════════════════╗"
echo "║   AR Memory Journal Setup & Build      ║"
echo "╔════════════════════════════════════════╗"
echo -e "${NC}"
echo ""

# Step 1: Determine phone type
echo -e "${YELLOW}📱 What type of phone do you have?${NC}"
echo ""
echo "  1) iPhone (iOS)"
echo "  2) Android"
echo ""
read -p "Enter choice (1 or 2): " phone_choice
echo ""

if [ "$phone_choice" == "1" ]; then
    PLATFORM="iOS"
    BUILD_TARGET="ios"
elif [ "$phone_choice" == "2" ]; then
    PLATFORM="Android"
    BUILD_TARGET="android"
else
    echo -e "${RED}Invalid choice. Exiting.${NC}"
    exit 1
fi

echo -e "${GREEN}✓ Selected: $PLATFORM${NC}"
echo ""

# Step 2: Check prerequisites
echo -e "${YELLOW}🔍 Checking prerequisites...${NC}"
echo ""

# Check Unity
UNITY_PATH="/Applications/Unity/Hub/Editor/6000.2.6f2/Unity.app/Contents/MacOS/Unity"
if [ -f "$UNITY_PATH" ]; then
    echo -e "${GREEN}✓ Unity found${NC}"
else
    echo -e "${RED}✗ Unity not found at expected location${NC}"
    echo "  Please install Unity 2022.3 LTS or newer"
    echo "  Download from: https://unity.com/download"
    exit 1
fi

# Platform-specific checks
if [ "$PLATFORM" == "iOS" ]; then
    # Check Xcode
    if command -v xcodebuild &> /dev/null; then
        echo -e "${GREEN}✓ Xcode found${NC}"
    else
        echo -e "${RED}✗ Xcode not found${NC}"
        echo "  Install from Mac App Store"
        exit 1
    fi
    
    # Check for connected iOS device
    if xcrun xctrace list devices 2>/dev/null | grep -q "iPhone"; then
        echo -e "${GREEN}✓ iPhone detected${NC}"
    else
        echo -e "${YELLOW}⚠ No iPhone detected (you can connect it later)${NC}"
    fi
    
elif [ "$PLATFORM" == "Android" ]; then
    # Check ADB
    if command -v adb &> /dev/null; then
        echo -e "${GREEN}✓ ADB (Android Debug Bridge) found${NC}"
        
        # Check for connected Android device
        ADB_DEVICES=$(adb devices | grep -v "List" | grep device | wc -l)
        if [ "$ADB_DEVICES" -gt 0 ]; then
            echo -e "${GREEN}✓ Android device connected${NC}"
            DEVICE_CONNECTED=true
        else
            echo -e "${YELLOW}⚠ No Android device connected${NC}"
            echo "  Connect your phone and enable USB debugging"
            DEVICE_CONNECTED=false
        fi
    else
        echo -e "${YELLOW}⚠ ADB not found${NC}"
        echo "  Install with: brew install android-platform-tools"
        read -p "Continue without ADB? (y/n): " continue_choice
        if [ "$continue_choice" != "y" ]; then
            exit 1
        fi
        DEVICE_CONNECTED=false
    fi
fi

echo ""

# Step 3: API Key
echo -e "${YELLOW}🔑 Gemini API Key Setup${NC}"
echo ""
echo "Do you have a Google Gemini API key?"
echo "(Optional - enables AI-enhanced memory descriptions)"
echo ""
read -p "Enter API key (or press Enter to skip): " api_key
echo ""

if [ -n "$api_key" ]; then
    echo -e "${GREEN}✓ API key will be configured${NC}"
    # TODO: Automatically inject API key into Unity scene
else
    echo -e "${YELLOW}⚠ Skipping API key (you can add it later in Unity)${NC}"
fi

echo ""

# Step 4: Build confirmation
echo -e "${YELLOW}🛠 Ready to build!${NC}"
echo ""
echo "  Platform: $PLATFORM"
echo "  Unity: Found"
if [ "$PLATFORM" == "iOS" ]; then
    echo "  Xcode: Found"
elif [ "$PLATFORM" == "Android" ]; then
    echo "  Device: $([ "$DEVICE_CONNECTED" == true ] && echo 'Connected' || echo 'Not connected')"
fi
echo ""
read -p "Start build? (y/n): " build_confirm

if [ "$build_confirm" != "y" ]; then
    echo "Build cancelled."
    exit 0
fi

echo ""
echo -e "${CYAN}════════════════════════════════════════${NC}"
echo -e "${GREEN}🚀 Starting build process...${NC}"
echo -e "${CYAN}════════════════════════════════════════${NC}"
echo ""

# Run the build
./build.sh "$BUILD_TARGET"

# Post-build instructions
echo ""
echo -e "${CYAN}════════════════════════════════════════${NC}"
echo -e "${GREEN}✅ Build Complete!${NC}"
echo -e "${CYAN}════════════════════════════════════════${NC}"
echo ""

if [ "$PLATFORM" == "iOS" ]; then
    echo -e "${YELLOW}📱 Next Steps:${NC}"
    echo ""
    echo "1. Open the Xcode project:"
    echo "   open 'Builds/iOS/Unity-iPhone.xcodeproj'"
    echo ""
    echo "2. Connect your iPhone via USB cable"
    echo ""
    echo "3. In Xcode:"
    echo "   - Select your iPhone from device dropdown"
    echo "   - Click the ▶️ Play button to build and run"
    echo ""
    echo "4. On your iPhone (first time):"
    echo "   - Settings → General → VPN & Device Management"
    echo "   - Trust your developer certificate"
    echo ""
    
elif [ "$PLATFORM" == "Android" ]; then
    echo -e "${YELLOW}📱 Next Steps:${NC}"
    echo ""
    echo "APK Location: Builds/ARMemoryJournal.apk"
    echo ""
    
    if [ "$DEVICE_CONNECTED" == true ]; then
        echo "Your device is connected. Install now?"
        read -p "(y/n): " install_now
        
        if [ "$install_now" == "y" ]; then
            echo ""
            echo "Installing..."
            adb install -r "Builds/ARMemoryJournal.apk"
            
            if [ $? -eq 0 ]; then
                echo ""
                echo -e "${GREEN}✅ App installed successfully!${NC}"
                echo ""
                echo "Launch the app on your phone:"
                echo "Look for 'AR Memory Journal' in your app drawer"
            else
                echo -e "${RED}Installation failed${NC}"
                echo "Try manually:"
                echo "adb install -r Builds/ARMemoryJournal.apk"
            fi
        fi
    else
        echo "To install on your phone:"
        echo ""
        echo "Option 1 - Via ADB:"
        echo "  1. Connect phone via USB"
        echo "  2. Enable USB debugging"
        echo "  3. Run: adb install -r Builds/ARMemoryJournal.apk"
        echo ""
        echo "Option 2 - Manual:"
        echo "  1. Copy APK to your phone"
        echo "  2. Open file manager, tap the APK"
        echo "  3. Tap 'Install'"
    fi
fi

echo ""
echo -e "${CYAN}════════════════════════════════════════${NC}"
echo -e "${GREEN}🎉 Setup complete! Enjoy your AR Memory Journal!${NC}"
echo -e "${CYAN}════════════════════════════════════════${NC}"
echo ""
echo "For troubleshooting, see: PHONE_SETUP.md"
echo ""

