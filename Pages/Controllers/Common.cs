using System.Data;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;


namespace RazorPages_BoilerPlate.Pages.Controllers
{
    public class Search
    {
        public string drpSearchByValue { get; set; } = "";
        public string searchTerm { get; set; } = "";
    }

    public class SelectItems
    {
        public int id { get; set; }
        public string text { get; set; }
    }

    public class Common
    {
        public static bool IsValidDataTable(DataTable dtToValidate)
        {
            bool isValid = false;

            if (dtToValidate != null)
            {
                if (dtToValidate.Rows.Count > 0)
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                }
            }
            else
            {
                isValid = false;
            }
            return isValid;
        }

        public static bool IsValidDataSet(DataSet dsToValidate)
        {
            bool isValid = false;
            if (dsToValidate != null)
            {
                foreach (DataTable dt in dsToValidate.Tables)
                {
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            isValid = true;
                        }
                        else
                        {
                            isValid = false;
                            break;
                        }
                    }
                    else
                    {
                        isValid = false;
                        break;
                    }
                }
            }
            return isValid;
        }

        public void MoveToBin(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var folder = filePath.Split('/')[1];
                var fileName = filePath.Split('/')[2];

                var path = Path.Combine(Directory.GetCurrentDirectory(), $"wwwroot\\{folder}", $"{fileName}");

                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        public virtual string ProcessFile(IFormFile formFile, string rootFolder)
        {
            string path = string.Empty;
            string rootPath = Path.Combine(Directory.GetCurrentDirectory(), $"wwwroot/{rootFolder}");
            //create folder if not exist
            if (!Directory.Exists(rootPath))
                Directory.CreateDirectory(rootPath);
            if (formFile != null)
            {
                FileInfo fileInfo = new FileInfo(formFile.FileName);
                string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(fileInfo.Name) + fileInfo.Extension;
                string filePath = Path.Combine(rootPath, fileName);
                path = $"/{rootFolder}/{fileName}";
                using var stream = new FileStream(filePath, FileMode.Create);
                formFile.CopyTo(stream);
            }
            return path;
        }

        public static DateTime? ConvertToDateTime(object value) => value != null && value != DBNull.Value && !string.IsNullOrWhiteSpace(value.ToString()) && !string.IsNullOrWhiteSpace(value.ToString())
           ? Convert.ToDateTime(value)
           : null;

        public static bool ConvertToBool(object value) => value != null && value != DBNull.Value && !string.IsNullOrWhiteSpace(value.ToString())
           ? Convert.ToBoolean(value)
           : false;

        public static int ConvertToInt(object? value) => value != null && value != DBNull.Value && !string.IsNullOrWhiteSpace(value.ToString())
           ? Convert.ToInt32(value)
           : 0;
        
        public static double ConvertToDouble(object value) => value != null && value != DBNull.Value && !string.IsNullOrWhiteSpace(value.ToString())
           ? Convert.ToDouble(value)
           : 0;

        public static string GetCurrentBrowserName(string userAgent)
        {

            if (!string.IsNullOrEmpty(userAgent))
            {
                if (userAgent.Contains("Chrome") && userAgent.Contains("Safari"))
                {
                    return "Google Chrome";
                }
                else if (userAgent.Contains("Firefox"))
                {
                    return "Mozilla Firefox";
                }
                else if (userAgent.Contains("MSIE") || userAgent.Contains("Trident"))
                {
                    return "Internet Explorer";
                }
                else if (userAgent.Contains("Edge"))
                {
                    return "Microsoft Edge";
                }
                else if (userAgent.Contains("Safari") && !userAgent.Contains("Chrome"))
                {
                    return "Apple Safari";
                }
                else if (userAgent.Contains("Opera") || userAgent.Contains("OPR"))
                {
                    return "Opera";
                }
                else if (userAgent.Contains("SamsungBrowser"))
                {
                    return "Samsung Internet";
                }
                else if (userAgent.Contains("Brave"))
                {
                    return "Brave Browser";
                }
                else if (userAgent.Contains("Vivaldi"))
                {
                    return "Vivaldi";
                }
                else if (userAgent.Contains("UCBrowser"))
                {
                    return "UC Browser";
                }
                else if (userAgent.Contains("Yandex"))
                {
                    return "Yandex Browser";
                }
                else if (userAgent.Contains("Chromium"))
                {
                    return "Chromium";
                }
                else
                {
                    return "Unknown Browser";
                }
            }
            else
            {
                return "User-Agent header is empty or missing.";
            }

        }

        public async static Task<DataTable> ReadExcelFileAsync(Stream stream, int headerIndex, string fileExtension)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var dt = new DataTable();

                    if (fileExtension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        using (var reader = new StreamReader(stream))
                        {
                            int currentLine = 0;
                            while (!reader.EndOfStream)
                            {
                                var line = reader.ReadLine();
                                if (string.IsNullOrWhiteSpace(line)) continue;

                                var values = line.Split(',');

                                if (currentLine == headerIndex)
                                {
                                    // Create columns
                                    foreach (var header in values)
                                    {
                                        dt.Columns.Add(header?.Trim() ?? $"Column{dt.Columns.Count + 1}");
                                    }
                                }
                                else if (currentLine > headerIndex)
                                {
                                    // Add data rows
                                    var row = dt.NewRow();
                                    for (int i = 0; i < dt.Columns.Count && i < values.Length; i++)
                                    {
                                        row[i] = values[i].Trim();
                                    }
                                    dt.Rows.Add(row);
                                }
                                currentLine++;
                            }
                        }

                        return dt.Rows.Count > 0
                            ? dt.AsEnumerable()
                                .Where(row => row.ItemArray.Any(field => field != null && !string.IsNullOrWhiteSpace(field.ToString())))
                                .CopyToDataTable()
                            : dt;
                    }

                    // Handle Excel files (.xls and .xlsx)
                    IWorkbook workbook = fileExtension.Equals(".xls", StringComparison.OrdinalIgnoreCase)
                        ? new HSSFWorkbook(stream) // .xls
                        : fileExtension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
                            ? new XSSFWorkbook(stream) // .xlsx
                            : throw new InvalidOperationException("Unsupported file format");

                    var sheet = workbook.GetSheetAt(0);
                    int rowCount = sheet.PhysicalNumberOfRows;

                    if (rowCount <= headerIndex) return new DataTable();

                    var headerRow = sheet.GetRow(headerIndex);
                    if (headerRow != null)
                    {
                        for (int colIndex = 0; colIndex < headerRow.LastCellNum; colIndex++)
                        {
                            var cell = headerRow.GetCell(colIndex);
                            dt.Columns.Add(cell?.ToString().Trim() ?? $"Column{colIndex + 1}");
                        }
                    }

                    for (int rowIndex = headerIndex + 1; rowIndex < rowCount; rowIndex++)
                    {
                        var row = sheet.GetRow(rowIndex);
                        if (row != null)
                        {
                            var values = new object[row.LastCellNum];

                            for (int colIndex = 0; colIndex < row.LastCellNum; colIndex++)
                            {
                                var cell = row.GetCell(colIndex);

                                if (cell != null)
                                {
                                    if (cell.CellType == NPOI.SS.UserModel.CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                                    {
                                        string format = cell.CellStyle.GetDataFormatString().ToLowerInvariant();
                                        DateTime? dateValue = cell.DateCellValue;

                                        if (format.Contains("h") && !format.Contains("d") && !format.Contains("y"))
                                        {
                                            values[colIndex] = dateValue?.ToString("HH:mm").Trim();
                                        }
                                        else if ((format.Contains("d") || format.Contains("y")) && format.Contains("h"))
                                        {
                                            values[colIndex] = dateValue?.ToString("dd-MM-yyyy HH:mm").Trim();
                                        }
                                        else
                                        {
                                            values[colIndex] = dateValue?.ToString("dd-MM-yyyy").Trim();
                                        }
                                    }
                                    else
                                    {
                                        values[colIndex] = cell.ToString().Trim();
                                    }
                                }
                                else
                                {
                                    values[colIndex] = DBNull.Value;
                                }
                            }

                            dt.Rows.Add(values);
                        }
                    }

                    return dt.Rows.Count > 0
                        ? dt.AsEnumerable()
                            .Where(row => row.ItemArray.Any(field => field != null && !string.IsNullOrWhiteSpace(field.ToString())))
                            .CopyToDataTable()
                        : dt;
                });

            }
            catch (Exception)
            {
                throw;
            }
        }

        public static string EncryptTheUserInfo(string inputString)
        {
            if (!string.IsNullOrEmpty(inputString))
            {
                return inputString;
                if (inputString.Length < 2)
                {
                    return inputString;
                }

                return inputString[0] + "XXXXXXX" + inputString[inputString.Length - 1];
            }
            else
            {
                return "";
            }
        }

        public static string ParseCoordinates(object obj)
        {
            if (obj != DBNull.Value)
            {
                string? objString = obj.ToString();
                if (!string.IsNullOrWhiteSpace(objString) && objString != "null|null")
                {
                    string[] parts = objString.Split('|');
                    return $"Latitude: {parts[0]}, Longitude: {parts[1]}";
                }
                else
                {
                    return "Location not captured";
                }
            }
            else
            {
                return string.Empty;
            }
        }

        public static string ParseTime(object obj)
        {
            if (obj != DBNull.Value && !string.IsNullOrWhiteSpace(obj.ToString()))
            {
                DateTime? dateTime = ConvertToDateTime(obj.ToString() ?? throw new Exception("Date not found"));
                return $"Date: {dateTime?.ToString("yyyy-MM-dd")}, Time: {dateTime?.ToString("hh:mm tt")}";
                //return dateTime?.ToString("Date: yyyy-MM-dd, Time: hh:mm tt") ?? throw new Exception();
            }
            else
            {
                return string.Empty;
            }
        }

        public static string? ConvertToFormattedDate(object value) => value != null && value != DBNull.Value && !string.IsNullOrWhiteSpace(value.ToString()) && DateTime.TryParse(value.ToString(), out var dt)
        ? dt.ToString("dd-MM-yyyy")
        : null;
    }
}
