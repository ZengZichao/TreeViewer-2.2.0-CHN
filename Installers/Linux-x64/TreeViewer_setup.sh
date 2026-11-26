#!/bin/sh

fail()
{
    printf '\n安装失败：%s\n\n' "$1" >&2
    exit 1
}

#检查当前用户是否为 root
current_uid=$(id -u) || fail "无法确定当前用户身份。"
if [ "$current_uid" -ne 0 ]; then
    printf "\n欢迎使用 TreeViewer 安装程序！\n\n"
    printf "此脚本需要以 root 用户身份运行！\n\n"
    exit 1
fi

if [ ! -f NOTICE.txt ]; then
    fail "无法读取修改声明 NOTICE.txt。"
fi

cat NOTICE.txt
printf '\n'

if ! more -e Licence.txt; then
    fail "无法读取许可协议 Licence.txt。"
fi

confirm="a"

while [ "$confirm" != "Y" ] && [ "$confirm" != "y" ] && [ "$confirm" != "N" ] && [ "$confirm" != "n" ]; do
    printf '%s' "是否同意许可条款？[Y/n] "
    if ! IFS= read -r confirm; then
        fail "输入已结束，安装已中止。"
    fi
done

if [ "$confirm" != "Y" ] && [ "$confirm" != "y" ]; then
    printf "\nTreeViewer 安装已中止。\n\n"
    exit 0
fi

prefix="/usr/lib"

printf "\n现在将复制 TreeViewer 程序文件。\n\n默认安装位置为：$prefix/TreeViewer\n"

confirm="a"

while [ "$confirm" != "Y" ] && [ "$confirm" != "y" ] && [ "$confirm" != "N" ] && [ "$confirm" != "n" ]; do
    printf '%s' "是否安装到默认位置？[Y/n] "
    if ! IFS= read -r confirm; then
        fail "输入已结束，安装已中止。"
    fi
done

if [ "$confirm" != "Y" ] && [ "$confirm" != "y" ]; then
    printf '%s' "请输入新的安装位置： "
    if ! IFS= read -r prefix || [ -z "$prefix" ]; then
        fail "未指定有效的安装位置，安装已中止。"
    fi
fi

printf "\nTreeViewer 将安装到：$prefix/TreeViewer\n"

confirm="a"

while [ "$confirm" != "Y" ] && [ "$confirm" != "y" ] && [ "$confirm" != "N" ] && [ "$confirm" != "n" ]; do
    printf '%s' "是否继续？[Y/n] "
    if ! IFS= read -r confirm; then
        fail "输入已结束，安装已中止。"
    fi
done

if [ "$confirm" != "Y" ] && [ "$confirm" != "y" ]; then
    printf "\n已中止。\n\n"
    exit 0
fi

if [ ! -d TreeViewer-Linux-x64 ]; then
    fail "找不到待安装的 TreeViewer-Linux-x64 目录。"
fi

if ! rm -rf "${prefix}/TreeViewer"; then
    fail "无法删除旧的 TreeViewer 安装目录。"
fi

if ! mv TreeViewer-Linux-x64 "${prefix}/TreeViewer"; then
    fail "无法复制 TreeViewer 程序文件。"
fi

if ! chmod +x "${prefix}/TreeViewer/TreeViewer" "${prefix}/TreeViewer/TreeViewerCommandLine" "${prefix}/TreeViewer/DebuggerClient"; then
    fail "无法设置 TreeViewer 可执行文件的权限。"
fi

if ! sed -i "s;@PATHHERE@;$prefix/TreeViewer/TreeViewer;g" "${prefix}/TreeViewer/io.github.arklumpus.TreeViewer.desktop"; then
    fail "无法更新 TreeViewer 桌面入口中的程序路径。"
fi

install_user=${SUDO_USER:-${USER:-root}}
user_entry=$(getent passwd "$install_user") || fail "无法找到用户 $install_user 的主目录。"
USER_HOME=$(printf '%s\n' "$user_entry" | cut -d: -f6) || fail "无法确定用户 $install_user 的主目录。"

if [ -z "$USER_HOME" ]; then
    fail "用户 $install_user 的主目录为空。"
fi

if ! rm -rf "${USER_HOME}/.local/share/TreeViewer"/modules*; then
    fail "无法清理旧的 TreeViewer 模块。"
fi

printf "\n现在将把 TreeViewer 添加到桌面菜单。仅当您正在没有\n桌面环境的系统上安装 TreeViewer 时，才应跳过此步骤。\n"

confirm="a"

while [ "$confirm" != "Y" ] && [ "$confirm" != "y" ] && [ "$confirm" != "N" ] && [ "$confirm" != "n" ]; do
    printf '%s' "是否继续？[Y/n] "
    if ! IFS= read -r confirm; then
        fail "输入已结束，安装已中止。"
    fi
done

if [ "$confirm" != "Y" ] && [ "$confirm" != "y" ]; then
    printf "\n未将 TreeViewer 添加到桌面菜单。\n"
else
    if ! command -v xdg-icon-resource >/dev/null 2>&1; then
        fail "找不到 xdg-icon-resource，无法安装桌面图标。"
    fi

    if ! command -v xdg-desktop-menu >/dev/null 2>&1; then
        fail "找不到 xdg-desktop-menu，无法安装桌面菜单项。"
    fi

    for size in 16 32 48 64 256 512; do
        if ! xdg-icon-resource install --novendor --context apps --size "$size" "${prefix}/TreeViewer/Icons/Program-${size}.png" io.github.arklumpus.TreeViewer; then
            fail "无法安装 ${size} 像素的 TreeViewer 桌面图标。"
        fi
    done

    if ! xdg-desktop-menu install --novendor "${prefix}/TreeViewer/io.github.arklumpus.TreeViewer.desktop"; then
        fail "无法将 TreeViewer 添加到桌面菜单。"
    fi

    printf "\n已将 TreeViewer 添加到桌面菜单。\n"
fi

printf "\n现在将在 /usr/bin 中为 TreeViewer 和\nTreeViewerCommandLine 可执行文件创建符号链接。\n"

confirm="a"

while [ "$confirm" != "Y" ] && [ "$confirm" != "y" ] && [ "$confirm" != "N" ] && [ "$confirm" != "n" ]; do
    printf '%s' "是否继续？[Y/n] "
    if ! IFS= read -r confirm; then
        fail "输入已结束，安装已中止。"
    fi
done

if [ "$confirm" != "Y" ] && [ "$confirm" != "y" ]; then
    printf "\n未创建符号链接。\n"
    exit 0
else
    if ! ln -sf "${prefix}/TreeViewer/TreeViewer" "${prefix}/TreeViewer/TreeViewerCommandLine" /usr/bin; then
        fail "无法创建 TreeViewer 命令的符号链接。"
    fi
    printf "\n符号链接已创建。\n"
fi

printf "\n安装完成！\n\n"
