# SX Tarkov Ready 1.1 AUTO

## [⬇ СКАЧАТЬ ГОТОВЫЙ EXE — Windows 10/11](https://github.com/reyrevlis-lang/SX-Tarkov-Ready/releases/download/v1.1/SX-Tarkov-Ready.exe)

[Скачать ZIP с программой и инструкцией](https://github.com/reyrevlis-lang/SX-Tarkov-Ready/releases/download/v1.1/SX-Tarkov-Ready-1.1-AUTO.zip) · [Релиз и контрольные суммы](https://github.com/reyrevlis-lang/SX-Tarkov-Ready/releases/tag/v1.1)

Просто скачайте и запустите EXE. Установка и Visual Studio не нужны. Сборка GitHub прошла самопроверку.

Лёгкая портативная утилита Windows 10/11 для подготовки Escape from Tarkov через Steam.

1. Распакуйте ZIP и запустите SX-Tarkov-Ready.exe. Сохраните работу в браузерах.
2. Нажмите «Подготовить и запустить». Программа сама найдёт браузеры и Spotify в текущем сеансе Windows, запросит штатное закрытие окон, подождёт 5 секунд и запустит Tarkov через Steam.
3. При необходимости нажмите «Отменить запуск» во время таймера. Если программа просит сохранить данные, она не будет принудительно завершена. Если Tarkov уже запущен, закрытие приложений не производится. Кнопка «Без подготовки» запускает игру без закрытия программ.

Не затрагивает Discord, Steam, античит, системные службы, мессенджеры и игровые лаунчеры. Не меняет Windows, драйверы, настройки питания, сеть, реестр, файл подкачки, кеши, файлы игры или античит. Без администратора. Желательно SSD и 32 ГБ RAM; прирост не гарантируется.

## Сборка из исходников (для разработчиков)

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:SX-Tarkov-Ready.exe SX-Tarkov-Ready.cs
```

Самопроверка: `SX-Tarkov-Ready.exe --selftest` (код завершения 0). Не закрывает приложения и не запускает игру. Локальная сборка прошла проверку. Фактический прирост скорости на целевом ПК пока не измерялся.
