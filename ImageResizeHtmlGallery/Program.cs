using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

// Simple image gallery generator:
// - Finds images in the current directory
// - Creates thumbnails in a `thumbs` subfolder
// - Writes an `index.html` gallery that links each thumbnail to the original image

class Program
{
    static int Main(string[] args)
    {
        try
        {
            var dir = Directory.GetCurrentDirectory();
            Console.WriteLine($"Scanning directory: {dir}");

            string[] extensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff" };

            var images = Directory.EnumerateFiles(dir, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => extensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .ToList();

            if (!images.Any())
            {
                Console.WriteLine("No images found in the current directory.");
                return 0;
            }

            var thumbsDir = Path.Combine(dir, "thumbs");
            Directory.CreateDirectory(thumbsDir);

            const int maxThumbDimension = 200;

            foreach (var imgPath in images)
            {
                var fileName = Path.GetFileName(imgPath);
                var thumbPath = Path.Combine(thumbsDir, fileName);

                try
                {
                    using var image = Image.Load(imgPath);
                    var (w, h) = GetThumbnailSize(image.Width, image.Height, maxThumbDimension);
                    image.Mutate(x => x.Resize(w, h));
                    image.Save(thumbPath); // format inferred from extension
                    Console.WriteLine($"Created thumbnail: {Path.Combine("thumbs", fileName)}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed processing '{fileName}': {ex.Message}");
                }
            }

            // Build HTML
            var html = new StringBuilder();
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("  <meta charset=\"utf-8\"> ");
            html.AppendLine("  <title>Image Gallery</title>");
            html.AppendLine("  <style>");
			html.AppendLine("    body { background: #000000; background: radial-gradient(circle, rgba(0, 0, 0, 1) 0%, rgba(0, 0, 74, 1) 55%, rgba(65, 0, 186, 1) 100%); color: #ffffff; font-family: Arial, sans-serif; padding: 10px; } ");
            html.AppendLine("    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(160px, 1fr)); gap: 12px; } ");
            html.AppendLine("    .grid a { display: block; text-align: center; color: inherit; text-decoration: none; } ");
            html.AppendLine("    .grid img { max-width: 100%; height: auto; border: 1px solid #ddd; background: #f8f8f8; } ");
            html.AppendLine("    .caption { font-size: 0.85rem; margin-top: 6px; overflow: hidden; text-overflow: ellipsis; } ");
            html.AppendLine("  </style>");
			html.AppendLine("  <link href=\"../../styles/styles.css\" rel=\"stylesheet\" type=\"text/css\" />");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.Append("<script src=\"../../scripts/DropDownMenu.js\"></script>\r\n" +
                "   <ul id=\"TopDropDownMenu\">\r\n       " +
                "      <li class=\"TopLevelMenuItem\">\r\n" +
                "            <a id=\"HomeLink\" href=\"home.html\">Home</a>\r\n" +
                "        </li>\r\n" +
                "        <li>\r\n" +
                "            <!-- Pictures Dropdown Menu -->\r\n" +
                "            <a class=\"TopLevelMenuItem\" href=\"/Pictures.htm\" id=\"PicturesLink\" onmouseover=\"ddmOpen('PicturesMenu')\" onmouseout=\"mclosetime()\"> Pictures </a>\r\n" +
                "            <!-- Pictures Dropdown Menu Items -->\r\n" +
                "            <div id=\"PicturesMenu\" onmouseover=\"cancelDelayedMenuClose()\" onmouseout=\"mclosetime()\">\r\n" +
                "                <a href=\"../Dogs/PicturesOfDogs.htm\">Best Friends</a>\r\n" +
                "                <a href=\"PicturesOfNewYork.htm\">New York</a>\r\n" +
                "            </div>\r\n" +
                "        </li>\r\n" +
                "    </ul>\r\n" +
				"    <div style=\"clear: both\"></div>\r\n");
            html.AppendLine("<div class=\"grid\">");

            foreach (var imgPath in images)
            {
                var fileName = Path.GetFileName(imgPath);
                var thumbRel = Path.Combine("thumbs", fileName).Replace("\\", "/");
                var origRel = fileName.Replace("\\", "/");
                html.AppendLine($"  " +
                    $"  <a href=\"{origRel}\" target=\"_blank\">\n" +
                    $"    <img src=\"{thumbRel}\" alt=\"{fileName}\"/>\n" +
                    $"  </a>");
            }

            html.AppendLine("</div>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            var indexPath = Path.Combine(dir, "ImgGallery.html");
            File.WriteAllText(indexPath, html.ToString(), Encoding.UTF8);
            Console.WriteLine($"Wrote gallery to: {indexPath}");
            string chrome = "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe";

            Console.WriteLine($"Opening with Chrome: {indexPath}");
			Process p = Process.Start($"\"{chrome}\" \"{indexPath}\"");
            
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
            return 1;
        }
    }

    private static (int width, int height) GetThumbnailSize(int width, int height, int maxDimension)
    {
        if (width <= maxDimension && height <= maxDimension)
            return (width, height);
        var ratio = (double)maxDimension / Math.Max(width, height);
        return (Math.Max(1, (int)Math.Round(width * ratio)), Math.Max(1, (int)Math.Round(height * ratio)));
    }
}
