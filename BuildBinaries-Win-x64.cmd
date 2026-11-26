@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion

if "%~1"=="" (
	echo.
	echo 此工具需要以下参数：
	echo    代码签名证书使用者名称
	echo    智能卡 PIN
	
	exit /b 64
)

if "%~2"=="" (
	echo.
	echo 此工具需要以下参数：
	echo    代码签名证书使用者名称
	echo    智能卡 PIN
	
	exit /b 64
)

set "certsub=%~1"
set "certpin=%~2"

echo.
echo 正在创建二进制文件，目标平台 Win-x64

if not exist "Binary\Win-x64\" mkdir "Binary\Win-x64" || goto :error

echo.
echo 正在删除以前的构建...

if exist "Binary\Win-x64\" (
	for /f %%i in ('dir /a:d /b "Binary\Win-x64\*" 2^>nul') do rd /s /q "Binary\Win-x64\%%i" || goto :error
	if exist "Binary\Win-x64\*" (
		del "Binary\Win-x64\*" /s /f /q 1>nul 2>nul || goto :error
	)
)

echo.
echo 正在签名文件...

echo.
echo 正在生成待签名文件列表...

set n=0

for /f %%i in ('dir /b "Release\Win-x64\*.exe" 2^>nul') do set fileList[!n!]=Release\Win-x64\%%i && set /A n+=1
for /f %%i in ('dir /b "Release\Win-x64\*.dll" 2^>nul') do set fileList[!n!]=Release\Win-x64\%%i && set /A n+=1
for /f %%i in ('dir /a:d /b "Release\Win-x64\*" 2^>nul') do for /f %%j in ('dir /b "Release\Win-x64\%%i\*.dll" 2^>nul') do set fileList[!n!]=Release\Win-x64\%%i\%%j && set /A n+=1

if !n! == 0 (
	echo.
	echo Release\Win-x64 中没有可签名的文件。请先运行 BuildRelease.cmd Win-x64。
	goto :error
)

echo.
echo 有 !n! 个文件需要签名。

set /A max=!n!-1

set /A c=(!n!+9)/10

for /l %%i in (0,10,!max!) do (
	
	set /A ci=%%i/10 + 1
	
	echo.
	echo 正在签名第 !ci! 批，共 !c! 批
	
	set /A end=%%i+9
	
	if !end! gtr !max! set end=!max!
	
	set "currcmd="

	for /l %%j in (%%i,1,!end!) do set currcmd=!currcmd! !fileList[%%j]!
	
	call :sign || goto :error
	
	signtool verify /pa !currcmd! || goto :error
	
	echo.
)

echo.
echo 所有文件均已签名并验证！

echo.
echo 正在创建 MSI 安装程序...

cd Installers\Win-x64 || goto :error
call make.cmd || goto :error

echo.
echo 正在签名安装程序

set currcmd=TreeViewer-Win-x64.msi

call :sign || goto :error

signtool verify /pa !currcmd! || goto :error

echo.
echo 正在创建 ZIP 文件...

move SourceDir TreeViewer-Win-x64 || goto :error
if exist "TreeViewer-Win-x64.zip" del "TreeViewer-Win-x64.zip" || goto :error
zip -r TreeViewer-Win-x64.zip TreeViewer-Win-x64 || goto :zipError
move TreeViewer-Win-x64 SourceDir || goto :error

if exist "SourceDir\*" (
	for /f %%i in ('dir /a:d /b "SourceDir\*" 2^>nul') do rd /s /q "SourceDir\%%i" || goto :error
	del "SourceDir\*" /s /f /q 1>nul 2>nul || goto :error
)

cd ..\.. || goto :error

move Installers\Win-x64\TreeViewer-Win-x64.msi Binary\Win-x64 || goto :error
move Installers\Win-x64\TreeViewer-Win-x64.zip Binary\Win-x64 || goto :error

echo.
echo 全部完成！

exit /b 0

:zipError
set "buildError=1"
del "TreeViewer-Win-x64.zip" 1>nul 2>nul
move TreeViewer-Win-x64 SourceDir
goto :error

:sign

set /A signAttempt=0

:trySign
set /A signAttempt+=1

scsigntool -pin "%certpin%" sign /fd sha256 /n "%certsub%" /tr "http://ts.ssl.com" /td sha256 /v /a /d "TreeViewer：用于绘制系统发育树的跨平台软件（中文汉化版）" /du "https://treeviewer.org" !currcmd!

if not errorlevel 1 exit /B 0

if !signAttempt! GEQ 3 (
	echo.
	echo 签名在 3 次尝试后仍然失败。
	exit /B 1
)

echo.
echo 正在重试

goto trySign

:error
if not defined buildError set "buildError=%errorlevel%"
if "%buildError%" == "0" set "buildError=1"
echo.
echo 构建失败！错误代码：%buildError%
endlocal & exit /b %buildError%
