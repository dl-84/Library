using System.Collections.Generic;

namespace Settings.Types;

public union SettingsValidationResult<TSettings>(TSettings, List<SettingsError>)
    where TSettings : class;
