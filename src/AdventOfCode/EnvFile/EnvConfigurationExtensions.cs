using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.FileProviders.Physical;

namespace AdventOfCode.EnvFile;

/// <summary>
/// Provides extension methods for registering a <c>.env</c> file as an
/// <see cref="IConfigurationProvider"/> on an <see cref="IConfigurationBuilder"/>.
/// </summary>
public static class EnvConfigurationExtensions
{
    extension(IConfigurationBuilder builder)
    {
        /// <summary>
        /// Adds a <c>.env</c> file as a configuration source, resolved from the application's
        /// base directory.
        /// </summary>
        /// <param name="builder">The configuration builder to add the source to.</param>
        /// <param name="path">The file name or relative path of the <c>.env</c> file, relative to the base directory.</param>
        /// <param name="optional">
        /// <see langword="true"/> to skip the file silently when it does not exist;
        /// <see langword="false"/> (default) to throw when it is missing.
        /// </param>
        /// <param name="reloadOnChange">
        /// <see langword="true"/> to reload the configuration automatically when the file changes
        /// on disk; <see langword="false"/> (default) to load it once.
        /// </param>
        /// <returns>The same <see cref="IConfigurationBuilder"/> so additional calls can be chained.</returns>
        /// <remarks>
        /// The file provider is rooted at <see cref="AppContext.BaseDirectory"/>, so a bare file name
        /// such as <c>".env"</c> refers to the file next to the application binary.
        /// </remarks>
        public IConfigurationBuilder AddEnvFile(string path = ".env",
            bool optional = false,
            bool reloadOnChange = false)
        {
            var fileProvider = new PhysicalFileProvider(AppContext.BaseDirectory, ExclusionFilters.System);
            return AddEnvFile(builder, path: path, optional: optional, reloadOnChange: reloadOnChange, provider: fileProvider);
        }

        /// <summary>
        /// Adds a <c>.env</c> file as a configuration source, resolved through the specified
        /// <see cref="IFileProvider"/>.
        /// </summary>
        /// <param name="builder">The configuration builder to add the source to.</param>
        /// <param name="provider">The file provider used to locate the file.</param>
        /// <param name="path">The path of the <c>.env</c> file, relative to <paramref name="provider"/>.</param>
        /// <param name="optional">
        /// <see langword="true"/> to skip the file silently when it does not exist;
        /// <see langword="false"/> to throw when it is missing.
        /// </param>
        /// <param name="reloadOnChange">
        /// <see langword="true"/> to reload the configuration automatically when the file changes on disk.
        /// </param>
        /// <returns>The same <see cref="IConfigurationBuilder"/> so additional calls can be chained.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or empty.</exception>
        public IConfigurationBuilder AddEnvFile(IFileProvider provider,
            string path,
            bool optional,
            bool reloadOnChange)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentException.ThrowIfNullOrEmpty(path);

            return builder.AddEnvFile(s =>
            {
                s.FileProvider = provider;
                s.Path = path;
                s.Optional = optional;
                s.ReloadOnChange = reloadOnChange;
                s.ResolveFileProvider();
            });
        }

        /// <summary>
        /// Adds a <c>.env</c> file as a configuration source, configured by the supplied delegate.
        /// </summary>
        /// <param name="builder">The configuration builder to add the source to.</param>
        /// <param name="configureSource">Configures the <see cref="EnvConfigurationSource"/> (path, provider, options).</param>
        /// <returns>The same <see cref="IConfigurationBuilder"/> so additional calls can be chained.</returns>
        /// <remarks>
        /// This is the most flexible overload, mirroring the conventional <c>AddXxx(Action&lt;TSource&gt;)</c>
        /// pattern used by the Microsoft configuration providers.
        /// </remarks>
        public IConfigurationBuilder AddEnvFile(Action<EnvConfigurationSource> configureSource)
        {
            return builder.Add(configureSource);
        }
    }
}
