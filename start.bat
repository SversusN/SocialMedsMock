@echo off
:: Переключаем консоль на UTF-8, чтобы русские буквы отображались корректно
chcp 65001 >nul
setlocal

echo ==========================================
echo   Запуск SocialMedsMock (.NET Core 3.1)
echo ==========================================
echo.

:: Путь к dll (рядом с .sln, в папке publish)
set DLL_PATH=.\publish\SocialMedsMock.dll

:: Проверка наличия .NET Runtime
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [ОШИБКА] .NET Runtime не найден!
    echo Убедитесь, что .NET Core 3.1 Runtime установлен и добавлен в переменные среды PATH.
    pause
    exit /b 1
)

:: Проверка наличия dll
if not exist "%DLL_PATH%" (
    echo [ОШИБКА] Файл '%DLL_PATH%' не найден!
    echo.
    echo Сначала выполните сборку проекта через build.bat
    pause
    exit /b 1
)

echo Запуск приложения...
echo Путь к dll: %DLL_PATH%
echo.
echo Для остановки приложения нажмите Ctrl+C
echo ==========================================
echo.

:: Запуск приложения через dotnet
dotnet "%DLL_PATH%"

:: Если приложение завершилось с ошибкой
if %errorlevel% neq 0 (
    echo.
    echo ==========================================
    echo   Приложение завершилось с кодом ошибки: %errorlevel%
    echo ==========================================
)

pause