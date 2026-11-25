using System;
using System.Collections.Generic;
using Settings.Types;

namespace Settings;

public interface ISettingsStore<out TSettings>
{
    event Action<TSettings>? Saved;

    TSettings Current { get; }

    void DeleteFile();

    void DeleteFolder();

    List<SettingsError> Load(out string content);

    SettingsReadResult ReadRaw();

    void Save();

    void SaveRaw(string content);
}
