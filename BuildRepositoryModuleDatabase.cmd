@echo off
chcp 65001 >nul
setlocal DisableDelayedExpansion

set "argCount=0"
set "rootProvided=0"
set "keyProvided=0"
set "noInstallProvided=0"
set "installRequested=0"
set "manualsRequested=0"
set "verifyRequested=0"
set "helpRequested=0"
set "legacyMode="
set "safeArg=--no-install"

rem Preserve the documented single-key form without rebuilding its command line.
set "currentArg=%~1"
set "firstChar=%currentArg:~0,1%"
if not "%currentArg%" == "" if "%~2" == "" if not "%firstChar%" == "-" set "legacyMode=1"
if defined legacyMode goto runTool

:scanArgs
if "%~1" == "" goto argsParsed
set /A argCount+=1
set "currentArg=%~1"

if /I "%currentArg%" == "--help" goto handleHelp
if /I "%currentArg%" == "-h" goto handleHelp
if /I "%currentArg%" == "--root" goto handleRoot
if /I "%currentArg%" == "-r" goto handleRoot
if /I "%currentArg%" == "--key" goto handleKey
if /I "%currentArg%" == "-k" goto handleKey
if /I "%currentArg%" == "--no-install" goto handleNoInstall
if /I "%currentArg%" == "--install" goto handleInstall
if /I "%currentArg%" == "--manuals-only" goto handleManuals
if /I "%currentArg%" == "--verify" goto handleVerify

set "argPrefix=%currentArg:~0,7%"
if /I "%argPrefix%" == "--root=" goto handleRootEquals
set "argPrefix=%currentArg:~0,6%"
if /I "%argPrefix%" == "--key=" goto handleKeyEquals

shift
goto scanArgs

:handleHelp
set "helpRequested=1"
shift
goto scanArgs

:handleRoot
set "rootProvided=1"
shift
goto scanArgs

:handleRootEquals
set "rootProvided=1"
shift
goto scanArgs

:handleKey
set "keyProvided=1"
shift
goto scanArgs

:handleKeyEquals
set "keyProvided=1"
shift
goto scanArgs

:handleNoInstall
set "noInstallProvided=1"
set "safeArg="
shift
goto scanArgs

:handleInstall
set "installRequested=1"
shift
goto scanArgs

:handleManuals
set "manualsRequested=1"
shift
goto scanArgs

:handleVerify
set "verifyRequested=1"
shift
goto scanArgs

:argsParsed
if %argCount% == 0 goto usageError
if defined installRequested goto installNotSupported
if defined manualsRequested if defined verifyRequested goto conflictingModes
if defined helpRequested goto runTool
if not defined keyProvided if not defined manualsRequested if not defined verifyRequested goto missingKey

:runTool
echo.
echo 正在构建 BuildRepositoryModuleDatabase...

call :publish
if errorlevel 1 goto :error

echo.
echo 正在运行 BuildRepositoryModuleDatabase...

pushd Release\Win-x64
if errorlevel 1 goto :error
if defined helpRequested (
	BuildRepositoryModuleDatabase.exe %*
) else if defined legacyMode (
	BuildRepositoryModuleDatabase.exe --root ..\.. --key "%~1" --no-install
) else if defined rootProvided (
	BuildRepositoryModuleDatabase.exe %* %safeArg%
) else (
	BuildRepositoryModuleDatabase.exe --root ..\.. %* %safeArg%
)
set "toolError=%errorlevel%"
popd || goto :error
if not "%toolError%" == "0" set "buildError=%toolError%"
if not "%toolError%" == "0" goto :error

if defined helpRequested exit /B 0
if defined verifyRequested (
	echo.
	echo 仓库验证完成！
	exit /B 0
)
if defined manualsRequested (
	echo.
	echo 手册渲染完成！未修改模块包、索引或用户模块。
	exit /B 0
)

echo.
echo 正在创建仓库归档...

bash -c "tar -czf modules.tar.gz Modules" || goto :error
move /Y modules.tar.gz Modules\modules.tar.gz || goto :error

echo.
echo 全部完成！
exit /B 0

:usage
echo.
echo 用法：
echo   BuildRepositoryModuleDatabase.cmd --key ^<key_file^> [--root ^<root_path^>] [--no-install]
echo   BuildRepositoryModuleDatabase.cmd ^<key_file^>
echo   BuildRepositoryModuleDatabase.cmd --manuals-only [--root ^<root_path^>]
echo   BuildRepositoryModuleDatabase.cmd --verify [--root ^<root_path^>]
echo   BuildRepositoryModuleDatabase.cmd --help
echo.
echo 默认不删除用户模块，也不会清理 Modules 仓库目录。
echo 构建模式默认添加 --no-install；其余参数原样传递给 BuildRepositoryModuleDatabase.exe。
echo 如需修改用户模块列表或缓存，请显式直接调用已发布的工具并省略 --no-install。
exit /B 0

:usageError
echo.
echo 参数无效或缺失。
call :usage
exit /B 64

:missingKey
echo.
echo 签名构建需要 --key ^<key_file^>；--manuals-only 和 --verify 无需私钥。
goto usageError

:conflictingModes
echo.
echo --manuals-only 与 --verify 不能同时使用。
goto usageError

:installNotSupported
echo.
echo 包装器不允许默认修改用户模块，也不接受 --install。
echo 请直接调用 Release\Win-x64\BuildRepositoryModuleDatabase.exe 并显式省略 --no-install。
goto usageError

:publish
pushd src\BuildRepositoryModuleDatabase
if errorlevel 1 exit /B 1
dotnet publish -c Release /p:PublishProfile=Properties\PublishProfiles\Win-x64.pubxml
set "publishError=%errorlevel%"
popd || exit /B 1
exit /B %publishError%

:error
if not defined buildError set "buildError=%errorlevel%"
if "%buildError%" == "0" set "buildError=1"
echo.
echo 构建失败！错误代码：%buildError%
endlocal & exit /b %buildError%
