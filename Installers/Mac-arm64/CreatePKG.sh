#!/usr/bin/env zsh
set -euo pipefail

if [ "$#" -ne 4 ]; then
    echo "此脚本需要安装程序签名身份、Apple ID、App 专用密码和开发者团队 ID。"
    exit 64
fi

# Read the invariant project version instead of the localized assembly Description.
version_file="../../src/TreeViewer/TreeViewer.csproj"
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

echo
echo -e "\033[104m\033[97m 正在设置版本 $version \033[0m"
echo

rm -f TreeViewer.pkgproj

cp TreeViewer.pkgproj.original TreeViewer.pkgproj

sed -i '' "s/@@VersionHere@@/$version/g" TreeViewer.pkgproj

echo
echo -e "\033[104m\033[97m 正在创建 PKG \033[0m"
echo

packagesbuild TreeViewer.pkgproj

rm TreeViewer.pkgproj

cd ../../Release/Mac-arm64

pkgbuild --install-location /Applications --component "TreeViewer.app" "TreeViewer_signed.pkg"

mv "TreeViewer_signed.pkg" ../../Installers/Mac-arm64/

cd ../../Installers/Mac-arm64/

pkgutil --expand "TreeViewer_signed.pkg" "TreeViewer_signedPKG"

pkgutil --expand "TreeViewer.pkg" "TreeViewerPKG"

rm "TreeViewerPKG/TreeViewer.pkg/Payload"

mv "TreeViewer_signedPKG/Payload" "TreeViewerPKG/TreeViewer.pkg/"

rm "TreeViewer.pkg" "TreeViewer_signed.pkg"
rm -r "TreeViewer_signedPKG"

pkgutil --flatten "TreeViewerPKG" "TreeViewer.pkg"

rm -r "TreeViewerPKG"

echo
echo -e "\033[104m\033[97m 正在签名 PKG \033[0m"
echo

productsign --sign "$1" "TreeViewer.pkg" "TreeViewer_signed.pkg"

if [ -f "TreeViewer_signed.pkg" ]; then
	mv "TreeViewer_signed.pkg" "TreeViewer.pkg"
fi

pkgutil --check-signature "TreeViewer.pkg"

echo
echo -e "\033[104m\033[97m 正在公证 PKG \033[0m"
echo

xcrun notarytool submit TreeViewer.pkg --apple-id "$2" --password "$3" --team-id "$4" --wait
xcrun stapler staple TreeViewer.pkg
xcrun stapler validate TreeViewer.pkg

echo
echo -e "\033[94m全部完成！\033[0m"
echo