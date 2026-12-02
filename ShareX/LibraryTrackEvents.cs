#region License Information (GPL v3)

/*
    ShareX - A program that allows you to take screenshots and share any file type
    Copyright (c) 2007-2026 ShareX Team

    This program is free software; you can redistribute it and/or
    modify it under the terms of the GNU General Public License
    as published by the Free Software Foundation; either version 2
    of the License, or (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program; if not, write to the Free Software
    Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

    Optionally you can also view the license at <http://www.gnu.org/licenses/>.
*/

#endregion License Information (GPL v3)

using Pendo.Desktop;
using ShareX.HistoryLib;
using ShareX.HistoryLib.Forms;
using ShareX.MediaLib;
using ShareX.ScreenCaptureLib;
using ShareX.UploadersLib;
using System.Collections.Generic;
using System.Drawing;

namespace ShareX
{
    // Sends Pendo track events for outcomes that happen inside the library projects, which raise static events for the desktop app to report.
    public static class LibraryTrackEvents
    {
        private static bool registered;

        public static void Register()
        {
            if (registered)
            {
                return;
            }

            registered = true;

            ScrollingCaptureForm.CaptureCompleted += ScrollingCaptureForm_CaptureCompleted;
            HistoryImportForm.FolderImported += HistoryImportForm_FolderImported;
            HistoryForm.SearchPerformed += HistoryForm_SearchPerformed;
            UploadersConfigForm.OAuth2Completed += UploadersConfigForm_OAuth2Completed;
            CustomUploaderSettingsForm.CustomUploaderTested += CustomUploaderSettingsForm_CustomUploaderTested;
            VideoConverterForm.EncodingCompleted += VideoConverterForm_EncodingCompleted;
        }

        // Track a scrolling capture result after the stitched image is ready
        private static void ScrollingCaptureForm_CaptureCompleted(ScrollingCaptureStatus status, ScrollingCaptureOptions options, Bitmap result)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>
            {
                { "status", status.ToString() },
                { "scroll_method", options.ScrollMethod.ToString() },
                { "scroll_amount", options.ScrollAmount },
                { "auto_scroll_top", options.AutoScrollTop },
                { "auto_upload", options.AutoUpload }
            };

            if (result != null)
            {
                properties.Add("result_width", result.Width);
                properties.Add("result_height", result.Height);
            }

            PendoSdk.Track("scrolling_capture_completed", properties);
        }

        // Track files from a folder that were added to history
        private static void HistoryImportForm_FolderImported(int importedCount, bool onlyImportImageFiles, bool skipDuplicateFiles)
        {
            PendoSdk.Track("history_folder_imported", new Dictionary<string, object>
            {
                { "imported_count", importedCount },
                { "only_import_image_files", onlyImportImageFiles },
                { "skip_duplicate_files", skipDuplicateFiles }
            });
        }

        // Track a simple or advanced history search once the input settles
        private static void HistoryForm_SearchPerformed(string searchType, HistoryFilter filter, int resultsCount, int totalItems)
        {
            PendoSdk.Track("history_search_performed", new Dictionary<string, object>
            {
                { "search_type", searchType },
                { "results_count", resultsCount },
                { "total_items", totalItems },
                { "filter_favorites", filter.FilterFavorites },
                { "filter_date", filter.FilterDate },
                { "filter_host", filter.FilterHost },
                { "filter_type", filter.FilterType }
            });
        }

        // Track an OAuth2 login for a destination after the token exchange
        private static void UploadersConfigForm_OAuth2Completed(string uploader, bool success)
        {
            PendoSdk.Track("destination_account_connected", new Dictionary<string, object>
            {
                { "uploader", uploader },
                { "success", success }
            });
        }

        // Track the result of a custom uploader test request
        private static void CustomUploaderSettingsForm_CustomUploaderTested(CustomUploaderDestinationType destinationType, UploadResult result)
        {
            PendoSdk.Track("custom_uploader_tested", new Dictionary<string, object>
            {
                { "destination_type", destinationType.ToString() },
                { "success", !result.IsError },
                { "error_count", result.Errors.Count }
            });
        }

        // Track a finished video converter encode, including failed or stopped runs
        private static void VideoConverterForm_EncodingCompleted(VideoConverterOptions options, bool success, bool stopped)
        {
            PendoSdk.Track("video_converted", new Dictionary<string, object>
            {
                { "video_codec", options.VideoCodec.ToString() },
                { "video_quality", options.VideoQuality },
                { "use_bitrate", options.VideoQualityUseBitrate },
                { "use_custom_arguments", options.UseCustomArguments },
                { "success", success && !stopped },
                { "stopped", stopped }
            });
        }
    }
}