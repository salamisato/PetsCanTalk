using System;
using StardewModdingAPI;

namespace PetsCanTalk
{
    public interface IGenericModConfigMenuApi
    {
        /// <summary>Register a mod whose config can be edited through the UI. Must be called first.</summary>
        void Register(IManifest mod, Action reset, Action save, bool titleScreenOnly = false);

        /// <summary>Add a boolean option at the current position in the form.</summary>
        void AddBoolOption(IManifest mod, Func<bool> getValue, Action<bool> setValue, Func<string> name, Func<string> tooltip = null, string fieldId = null);
    }
}