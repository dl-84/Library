# Drittanbieter-Hinweise

`SdfReader` ist eine C#-Umsetzung des Leserteils von **sqlce** (Version 0.3.2, C++/Python) von boykopovar. Dateiformat-Konstanten, Aufbau der Seitenadressierung, des Systemkatalogs und der Zeilen sind daraus übernommen.

Quelle: <https://github.com/boykopovar/sqlce>

Lizenz von sqlce:

```
MIT License

Copyright (c) 2026 boykopovar

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

Abweichung von sqlce: Die Spalten einer Tabelle werden in der Reihenfolge der Katalogspalte `SysColumnPosition` gelesen, nicht nach `SysObjectOrdinal`. Mit sqlce 0.3.2 liefern Tabellen, in die später Spalten eingefügt wurden (z. B. `Shots`, `Weapons` in `.flex`-Dateien), falsche Werte.
