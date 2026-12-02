@echo off
:: Переключаем консоль на UTF-8, чтобы русские буквы отображались корректно
chcp 65001 >nul
setlocal

echo ==========================================
echo   Сборка проекта SocialMedsMock (.NET Core 3.1)
echo ==========================================
echo.

:: Настройки путей и сборки
set PROJECT_PATH=.\SocialMedsMock\SocialMedsMock.csproj
set CONFIG=Release
:: Папка publish будет создана рядом с .sln и .bat файлами
set OUTPUT_DIR=.\publish

:: Проверка наличия .NET SDK
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [ОШИБКА] .NET SDK не найден!
    echo Убедитесь, что .NET Core 3.1 SDK установлен и добавлен в переменные среды PATH.
    pause
    exit /b 1
)

echo [1/4] Очистка предыдущих сборок...
dotnet clean "%PROJECT_PATH%" --configuration %CONFIG% --verbosity quiet
if %errorlevel% neq 0 goto error
echo.

echo [2/4] Восстановление NuGet-пакетов...
dotnet restore "%PROJECT_PATH%" --verbosity quiet
if %errorlevel% neq 0 goto error
echo.

echo [3/4] Сборка проекта...
dotnet build "%PROJECT_PATH%" --configuration %CONFIG% --no-restore --verbosity quiet
if %errorlevel% neq 0 goto error
echo.

echo [4/4] Публикация проекта в папку '%OUTPUT_DIR%'...
dotnet publish "%PROJECT_PATH%" --configuration %CONFIG% --no-build --output "%OUTPUT_DIR%" --verbosity quiet
if %errorlevel% neq 0 goto error
echo.

echo ==========================================
echo   Сборка успешно завершена!
echo   Готовые файлы для запуска находятся в папке: %OUTPUT_DIR%
echo ==========================================
echo.
pause
exit /b 0

:error
echo.
echo ==========================================
echo   [ОШИБКА] Сборка завершилась с ошибкой!
echo   Проверьте вывод выше для получения деталей.
echo ==========================================
echo.
pause
exit /b 1