#!/usr/bin/env zsh
set -euo pipefail

if [ "$#" -ne 5 ]; then
    echo "此脚本需要以下参数："
    echo "    Developer ID 应用程序签名身份"
    echo "    Developer ID 安装程序签名身份"
    echo "    Apple ID（电子邮件地址）"
    echo "    此 Apple ID 的 App 专用密码"
    echo "    开发者团队 ID"
    exit 64
fi

rm -rf Binary/Mac-x64

mkdir -p Binary/Mac-x64

cd Installers/Mac-x64/

./CreateDMG.sh "$1" "$3" "$4" "$5"

cd ../..

mv TreeViewer.dmg Binary/Mac-x64/TreeViewer-Mac-x64.dmg

cd Installers/Mac-x64

./CreatePKG.sh "$2" "$3" "$4" "$5"

mv TreeViewer.pkg ../../Binary/Mac-x64/TreeViewer-Mac-x64.pkg

cd ../..
