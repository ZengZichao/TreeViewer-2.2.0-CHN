#!/usr/bin/env bash
set -euo pipefail

if [ "$#" -ne 4 ]; then
    echo "此脚本需要应用程序签名身份、Apple ID、App 专用密码和开发者团队 ID。"
    exit 64
fi

echo
echo -e "\033[104m\033[97m 正在添加可执行权限 \033[0m"
echo

cd ../../Release/Mac-arm64/TreeViewer.app/Contents/MacOS/

chmod +x TreeViewer TreeViewerCommandLine DebuggerClient

# The SDK derives invariant assembly and informational versions from this value.
# Do not derive the installer version from the localized assembly Description.
version_file="../../../../../src/TreeViewer/TreeViewer.csproj"
if [ ! -f "$version_file" ]; then
    echo "找不到版本文件：$version_file" >&2
    exit 1
fi
version=$(sed -n 's/^[[:space:]]*<Version>\([^<]*\)<\/Version>[[:space:]]*$/\1/p' "$version_file" | head -n 1)
case "$version" in
    ''|*[!0-9A-Za-z.+-]*)
        echo "无法从 $version_file 读取有效版本号。" >&2
        exit 1
        ;;
esac

echo -e "\033[104m\033[97m 正在设置版本号 $version \033[0m"
echo

sed -i '' "s/@@VersionHere@@/$version/g" ../Info.plist
sed -i '' "s/@@VersionHere@@/$version/g" ../Resources/DebuggerClient.app/Contents/Info.plist

echo -e "\033[104m\033[97m 正在为 DebuggerClient 创建符号链接 \033[0m"
echo

rm -rf ../Resources/DebuggerClient.app/Contents/MacOS/

mkdir ../Resources/DebuggerClient.app/Contents/MacOS/

for i in *; do
	ln -s "../../../../MacOS/$i" "../Resources/DebuggerClient.app/Contents/MacOS/$i"
done

rm ../Resources/DebuggerClient.app/Contents/MacOS/DebuggerClient

cp "DebuggerClient" "../Resources/DebuggerClient.app/Contents/MacOS/DebuggerClient"

cd ../../../

echo -e "\033[104m\033[97m 正在签名应用程序 \033[0m"
echo

codesign --deep --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" "TreeViewer.app/Contents/MacOS/createdump"

codesign --deep --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" "TreeViewer.app/Contents/MacOS/TreeViewer"

codesign --deep --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" "TreeViewer.app/Contents/MacOS/DebuggerClient"

codesign --deep --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" "TreeViewer.app/Contents/Resources/DebuggerClient.app/Contents/MacOS/DebuggerClient"

codesign --deep --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" "TreeViewer.app/Contents/MacOS/TreeViewerCommandLine"

find TreeViewer.app/ -name "*.dylib" -type f -exec codesign --deep --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" {} \;

codesign --deep --preserve-metadata="identifier,entitlements,requirements,flags,runtime" --force --timestamp --options=runtime --entitlements="TreeViewer.entitlements" --sign "$1" "TreeViewer.app"

codesign --verify -vvv --strict --deep "TreeViewer.app"

echo
echo -e "\033[104m\033[97m 正在公证应用程序 \033[0m"
echo

rm -f "TreeViewer.zip"

ditto -ck --rsrc --sequesterRsrc --keepParent "TreeViewer.app" "TreeViewer.zip"

xcrun notarytool submit TreeViewer.zip --apple-id "$2" --password "$3" --team-id "$4" --wait
xcrun stapler staple TreeViewer.app
xcrun stapler validate TreeViewer.app

rm -f "TreeViewer.zip"

cd ../..

echo
echo -e "\033[104m\033[97m 正在创建 DMG \033[0m"
echo

hdiutil create -volname "TreeViewer" -fs HFS+ -size 350m "TreeViewer.rw.dmg"

device=$(hdiutil attach -readwrite -noverify -noautoopen "TreeViewer.rw.dmg" | grep -e "^/dev/" | head -n1 | cut -f 1)

cp -a Release/Mac-arm64/TreeViewer.app /Volumes/TreeViewer/TreeViewer.app
cp Licence.rtf NOTICE.txt THIRD-PARTY-NOTICES.txt /Volumes/TreeViewer/

mkdir /Volumes/TreeViewer/.background/

cp Icons/Installers/DMG/DMGBackground.png /Volumes/TreeViewer/.background/background.png

echo '
tell application "Finder"
 tell disk "TreeViewer"
  open
  set current view of container window to icon view
  set toolbar visible of container window to false
  set statusbar visible of container window to false
  set the bounds of container window to {100, 100, 795, 790}
  set iconViewOptions to the icon view options of container window
  set arrangement of iconViewOptions to not arranged
  set background picture of iconViewOptions to file ".background:background.png"
  set icon size of iconViewOptions to 128
  set position of item "TreeViewer.app" of container window to {140, 260}
  set position of item "Licence.rtf" of container window to {348, 80}
  set position of item "NOTICE.txt" of container window to {348, 120}
  set position of item "THIRD-PARTY-NOTICES.txt" of container window to {348, 160}
  make new alias file at container window to POSIX file "/Applications" with properties {name:"Applications"}
  set position of item "Applications" of container window to {555, 260}
  close
  open
  update without registering applications
  close
 end tell
end tell' | osascript

cp Icons/Installers/DMG/DMGIcon.icns /Volumes/TreeViewer/.VolumeIcon.icns
SetFile -a C /Volumes/TreeViewer

sync
sync

hdiutil detach "$device"

hdiutil convert "TreeViewer.rw.dmg" -format UDZO -o "TreeViewer.dmg"

rm "TreeViewer.rw.dmg"

echo
echo -e "\033[104m\033[97m 正在签名 DMG \033[0m"
echo

codesign --deep --force --timestamp --sign "$1" "TreeViewer.dmg"

codesign --verify --verbose "TreeViewer.dmg"

echo
echo -e "\033[104m\033[97m 正在公证 DMG \033[0m"
echo

xcrun notarytool submit TreeViewer.dmg --apple-id "$2" --password "$3" --team-id "$4" --wait
xcrun stapler staple TreeViewer.dmg
xcrun stapler validate TreeViewer.dmg

echo
echo -e "\033[94m全部完成！\033[0m"
echo



