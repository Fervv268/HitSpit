using System;
using System.Xml.Linq;

namespace GameDevPlatform
{
    /// <summary>
    /// Utility class for parsing XML style files and configurations.
    /// Useful for game development projects that use XML-based style definitions,
    /// UI themes, or configuration files.
    /// </summary>
    public class StyleParser
    {
        /// <summary>
        /// Parses an XML style file and displays parsing results.
        /// </summary>
        /// <param name="filePath">Path to the XML style file to parse</param>
        public void ParseStyle(string filePath)
        {
            Console.WriteLine("🔍 Results  Parsing  reports - StyleParser.cs:19");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ - StyleParser.cs:20");

            try
            {
                XDocument styleDoc = XDocument.Load(filePath);
                Console.WriteLine($"✅ Selected styles: {filePath} - StyleParser.cs:25");

                // Display basic document information
                Console.WriteLine($"📄 Root element: {styleDoc.Root?.Name} - StyleParser.cs:28");
                Console.WriteLine($"📊 Total elements: {styleDoc.Descendants().Count()} - StyleParser.cs:29");

                // Parse and display style information
                ParseStyleElements(styleDoc);

                Console.WriteLine("✅ Style parsing completed successfully! - StyleParser.cs:34");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️  Error during style loading: {ex.Message} - StyleParser.cs:38");
                Console.WriteLine("💡 Make sure the XML file exists and is properly formatted. - StyleParser.cs:39");
            }
        }

        /// <summary>
        /// Parses individual style elements from the XML document.
        /// </summary>
        /// <param name="styleDoc">The loaded XML document</param>
        private void ParseStyleElements(XDocument styleDoc)
        {
            if (styleDoc.Root == null) return;

            Console.WriteLine("\n🎨 Style Elements Found: - StyleParser.cs:51");
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ - StyleParser.cs:52");

            foreach (var element in styleDoc.Root.Elements())
            {
                Console.WriteLine($"• {element.Name}: {element.Value} - StyleParser.cs:56");

                // Parse attributes if present
                if (element.HasAttributes)
                {
                    foreach (var attribute in element.Attributes())
                    {
                        Console.WriteLine($"└─ {attribute.Name}: {attribute.Value} - StyleParser.cs:63");
                    }
                }
            }
        }

        /// <summary>
        /// Validates if the XML file is a valid style configuration.
        /// </summary>
        /// <param name="filePath">Path to the XML file to validate</param>
        /// <returns>True if valid style file, false otherwise</returns>
        public bool ValidateStyleFile(string filePath)
        {
            try
            {
                XDocument styleDoc = XDocument.Load(filePath);

                // Basic validation - check for root element
                if (styleDoc.Root == null)
                {
                    Console.WriteLine("⚠️  Invalid style file: No root element found. - StyleParser.cs:83");
                    return false;
                }

                // Check for common style elements
                var styleElements = styleDoc.Root.Elements()
                    .Where(e => e.Name.LocalName.Contains("style", StringComparison.OrdinalIgnoreCase) ||
                               e.Name.LocalName.Contains("theme", StringComparison.OrdinalIgnoreCase) ||
                               e.Name.LocalName.Contains("config", StringComparison.OrdinalIgnoreCase));

                if (!styleElements.Any())
                {
                    Console.WriteLine("⚠️  Warning: No stylerelated elements found in the file. - StyleParser.cs:95");
                }

                Console.WriteLine("✅ Style file validation passed. - StyleParser.cs:98");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Style file validation failed: {ex.Message} - StyleParser.cs:103");
                return false;
            }
        }
    }
}</content>
<parameter name="filePath">c:\Users\xpini\Desktop\ProUp\GameDevPlatform\StyleParser.cs
