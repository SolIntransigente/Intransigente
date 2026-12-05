namespace Dazed.Vitals
{
    /// <summary>
    /// All the common paths and file extensions that the game may use
    /// </summary>
    public static class CommonPaths
    {
        public const string LocalizationFolderName = "localization";
        public const string ShadersFolderName = "shaders";
        public const string ResourcesFolderName = "resources";
        public const string FontsFolderName = "fonts";
        public const string PaisajeDataFolderName = "paisajes";
        public const string ExposedDataFile = ExposedDataFileNoExtension + ".data";
        public const string ExposedDataFileNoExtension = "expDat";
        public const string LogsFolderName = "logs";
        public const string MaterialFolderName = "materials";
        /// <summary>
        /// Includes the dot
        /// </summary>
        public const string VertexShaderFileExtension = ".vert";
        /// <summary>
        /// Includes the dot
        /// </summary>
        public const string FragmentShaderFileExtension = ".frag";
        /// <summary>
        /// Includes dot
        /// </summary>
        public const string MaterialExtension = ".material";
        /// <summary>
        /// Includes dot
        /// </summary>
        public const string PaisajeExtension = ".paisaje";

        ///LOCALE
        /// <summary>
        /// Includes dot
        /// </summary>
        public const string MainStringTablePath = CommonPaths.LocalizationFolderName + "/s.mainTable";
	    /// <summary>
        /// Includes dot
        /// </summary>
        public const string LocalInfoExtension = ".info";
        /// <summary>
        /// Includes dot
        /// </summary>
	    public const string StringTableFileExtension = ".st";

        public static string RelativeFontsFolder { get; } = Path.Combine(ResourcesFolderName, FontsFolderName);
        public static string RelativePaisajesFolder { get; } = Path.Combine(ResourcesFolderName, PaisajeDataFolderName);
        public static string RelativeMaterialsFolder {get;} = Path.Combine(ResourcesFolderName, MaterialFolderName);
        public static string MissingTexturePath { get; } = Path.Combine(ResourcesFolderName, "missingtexture.jpg");
    }
}
