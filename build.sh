#!/bin/bash

# AR Memory Journal Build Script
# Usage: ./build.sh [ios|android]

set -e

PROJECT_PATH="/Users/fka/Downloads/ar-memory-journal (2)"
UNITY_PATH="/Applications/Unity/Hub/Editor/6000.2.6f2/Unity.app/Contents/MacOS/Unity"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo -e "${GREEN}🚀 AR Memory Journal Build Script${NC}"
echo "=================================="

# Check if Unity is installed
if [ ! -f "$UNITY_PATH" ]; then
    echo -e "${RED}❌ Unity not found at $UNITY_PATH${NC}"
    echo "Please update UNITY_PATH in this script to match your Unity installation"
    exit 1
fi

# Determine build target
BUILD_TARGET="${1:-android}"

if [ "$BUILD_TARGET" == "ios" ]; then
    echo -e "${YELLOW}📱 Building for iOS...${NC}"
    "$UNITY_PATH" \
        -quit \
        -batchmode \
        -projectPath "$PROJECT_PATH" \
        -executeMethod BuildScript.BuildIOS \
        -logFile build_ios.log
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✅ iOS build completed successfully!${NC}"
        echo "Open the Xcode project in: $PROJECT_PATH/Builds/iOS/"
        echo "Then build and run from Xcode to deploy to your iPhone"
    else
        echo -e "${RED}❌ iOS build failed. Check build_ios.log for details${NC}"
        cat build_ios.log
        exit 1
    fi

elif [ "$BUILD_TARGET" == "android" ]; then
    echo -e "${YELLOW}🤖 Building for Android...${NC}"
    "$UNITY_PATH" \
        -quit \
        -batchmode \
        -projectPath "$PROJECT_PATH" \
        -executeMethod BuildScript.BuildAndroid \
        -logFile build_android.log
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✅ Android build completed successfully!${NC}"
        echo "APK location: $PROJECT_PATH/Builds/ARMemoryJournal.apk"
        echo ""
        echo "To install on your phone:"
        echo "1. Connect your Android device via USB"
        echo "2. Enable USB debugging on your phone"
        echo "3. Run: adb install -r Builds/ARMemoryJournal.apk"
    else
        echo -e "${RED}❌ Android build failed. Check build_android.log for details${NC}"
        cat build_android.log
        exit 1
    fi

else
    echo -e "${RED}Invalid build target: $BUILD_TARGET${NC}"
    echo "Usage: ./build.sh [ios|android]"
    exit 1
fi

echo ""
echo -e "${GREEN}🎉 Build process complete!${NC}"

