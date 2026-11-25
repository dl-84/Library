using System.Collections.Generic;

namespace SettingsStore.Types;

public union SettingsValidationResult<TSettings>(TSettings, List<SettingsError>)
    where TSettings : class;
