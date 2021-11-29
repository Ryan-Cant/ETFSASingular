cd C:\Clients\etfsa-neo\
if not exist "Release\ET.Web\Singular" mkdir Release\ET.Web\Singular
if not exist "Release\ET.Api" mkdir Release\ET.Api
if not exist "Release\ET.Neo.App" mkdir Release\ET.Neo.App
if not exist "Release\ET.Service" mkdir Release\ET.Service

xcopy /s /y Singular.Web\Files Release\ET.Web\Singular
if exist "Release\ET.Web\Web.config" del /q Release\ET.Web\Web.config

if exist "Release\ET.Api\Web.config" del /q Release\ET.Api\Web.config

xcopy /s /y EtfSA.Neo.App\build Release\ET.Neo.App
if exist "Release\ET.Neo.App\config.json" del /q Release\ET.Neo.App\config.json

cd EtfSA.Neo\ET.Service\bin\Debug
xcopy /s /y ET.Neo.Service.exe ..\..\..\..\Release\ET.Service
xcopy /s /y ET.Lib.dll ..\..\..\..\Release\ET.Service
xcopy /s /y Singular.Service.dll ..\..\..\..\Release\ET.Service
xcopy /s /y Singular.Web.dll ..\..\..\..\Release\ET.Service
xcopy /s /y Singular.Silverlight.dll ..\..\..\..\Release\ET.Service

pause