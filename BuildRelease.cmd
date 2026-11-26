@echo off
chcp 65001 >nul
setlocal

echo.

set "platform=%~1"

set found=0

if "%platform%" == "Linux-x64" set found=1
if "%platform%" == "Win-x64" set found=1
if "%platform%" == "Mac-x64" set found=1
if "%platform%" == "Mac-arm64" set found=1

if %found% == 0 (
	echo 指定的平台无效！有效选项为：Linux-x64, Win-x64, Mac-x64, 或 Mac-arm64
	exit /B 64
)

echo 正在构建目标平台 %platform%


echo.
echo 正在删除以前的构建...

if exist "Release\%platform%\" (
	for /f %%i in ('dir /a:d /b "Release\%platform%\*" 2^>nul') do rd /s /q "Release\%platform%\%%i" || goto :error
	if exist "Release\%platform%\*" (
		del "Release\%platform%\*" /s /f /q 1>nul 2>nul || goto :error
	)
)

echo.
echo 正在复制公共资源...

xcopy "src\Resources\%platform%" "Release\%platform%\" /s /y /h || goto :error

copy /b /y "LICENSE" "Release\%platform%\LICENSE" >nul || goto :error
copy /b /y "Licence.rtf" "Release\%platform%\Licence.rtf" >nul || goto :error
copy /b /y "NOTICE.txt" "Release\%platform%\NOTICE.txt" >nul || goto :error
copy /b /y "THIRD-PARTY-NOTICES.txt" "Release\%platform%\THIRD-PARTY-NOTICES.txt" >nul || goto :error
copy /b /y "CITATION.cff" "Release\%platform%\CITATION.cff" >nul || goto :error
if not exist "Release\%platform%\Fonts\" mkdir "Release\%platform%\Fonts" || goto :error
copy /b /y "src\TreeViewer\Fonts\LICENSE.txt" "Release\%platform%\Fonts\LICENSE.txt" >nul || goto :error

if "%platform%" == "Mac-x64" goto :macLegal
if "%platform%" == "Mac-arm64" goto :macLegal
goto :afterMacLegal

:macLegal
if not exist "Release\%platform%\TreeViewer.app\Contents\Resources\" mkdir "Release\%platform%\TreeViewer.app\Contents\Resources\" || goto :error
copy /b /y "LICENSE" "Release\%platform%\TreeViewer.app\Contents\Resources\LICENSE" >nul || goto :error
copy /b /y "Licence.rtf" "Release\%platform%\TreeViewer.app\Contents\Resources\Licence.rtf" >nul || goto :error
copy /b /y "NOTICE.txt" "Release\%platform%\TreeViewer.app\Contents\Resources\NOTICE.txt" >nul || goto :error
copy /b /y "THIRD-PARTY-NOTICES.txt" "Release\%platform%\TreeViewer.app\Contents\Resources\THIRD-PARTY-NOTICES.txt" >nul || goto :error
copy /b /y "CITATION.cff" "Release\%platform%\TreeViewer.app\Contents\Resources\CITATION.cff" >nul || goto :error
if not exist "Release\%platform%\TreeViewer.app\Contents\Resources\Fonts\" mkdir "Release\%platform%\TreeViewer.app\Contents\Resources\Fonts\" || goto :error
copy /b /y "src\TreeViewer\Fonts\LICENSE.txt" "Release\%platform%\TreeViewer.app\Contents\Resources\Fonts\LICENSE.txt" >nul || goto :error

:afterMacLegal

if "%platform%" == "Win-x64" (
	echo.
	echo 正在构建 Stairs...

	call :publish "src\Stairs" "%platform%"
	if errorlevel 1 goto :error
)

if "%platform%" == "Win-x64" (
	echo.
	echo 正在构建 Elevator...

	call :publish "src\Elevator" "%platform%"
	if errorlevel 1 goto :error
)

echo.
echo 正在构建 DebuggerClient...

call :publish "src\DebuggerClient" "%platform%"
if errorlevel 1 goto :error

echo.
echo 正在构建 TreeViewerCommandLine...

call :publish "src\TreeViewerCommandLine" "%platform%"
if errorlevel 1 goto :error

echo.
echo 正在构建 TreeViewer...

call :publish "src\TreeViewer" "%platform%"
if errorlevel 1 goto :error

if "%platform%" == "Win-x64" (
	echo.
	echo 正在构建 BuildRepositoryModuleDatabase...

	call :publish "src\BuildRepositoryModuleDatabase" "%platform%"
	if errorlevel 1 goto :error
	if not exist "Release\Win-x64\BuildRepositoryModuleDatabase.exe" goto :error

	echo.
	echo 正在检查 BuildRepositoryModuleDatabase 参数帮助...

	Release\Win-x64\BuildRepositoryModuleDatabase.exe --help
	if errorlevel 1 goto :error
)

echo.
echo 全部完成！
exit /B 0

:publish
pushd "%~1"
if errorlevel 1 exit /B 1
dotnet publish -c Release /p:PublishProfile=Properties\PublishProfiles\%~2.pubxml
set "publishError=%errorlevel%"
popd || exit /B 1
exit /B %publishError%

:error
set "buildError=%errorlevel%"
echo.
echo 构建失败！错误代码：%buildError%
exit /B %buildError%
