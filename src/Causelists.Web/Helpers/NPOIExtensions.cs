using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Web.Helpers
{
    public static class NPOIExtensions
    {
        public static IList<dto.CaseInfoImportExportDto> ConvertSheetToObjects(this ISheet sheet)
        {
            var caseInfoImportExportDto = new List<dto.CaseInfoImportExportDto>();
            try
            {
                if (sheet == null)
                {
                    throw new ArgumentNullException("shee is null ");
                }
                IRow headerRow = sheet.GetRow(0); //Get Header Row
                int cellCount = headerRow.LastCellNum;

                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++) //Read Excel File
                {
                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;
                    //if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                    var importRowData = new dto.CaseInfoImportExportDto();
                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        if (row.GetCell(j) != null)
                        {
                            switch (j)
                            {
                                case 0:
                                    {
                                        importRowData.PreviousDate = row.GetCell(j).ToString();
                                        break;
                                    }

                                case 1:
                                    {
                                        importRowData.CaseTitle = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 2:
                                    {
                                        importRowData.Court = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 3:
                                    {
                                        importRowData.Proceedings = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 4:
                                    {
                                        importRowData.NextDate = row.GetCell(j).ToString();
                                        break;
                                    }
                                //case 5:
                                //    {
                                //        importRowData.ClientType = row.GetCell(j).ToString();
                                //        break;
                                //    }
                                case 5:
                                    {
                                        importRowData.ClientName = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 6:
                                    {
                                        importRowData.ClientPhone1 = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 7:
                                    {
                                        importRowData.ClientPhone2 = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 8:
                                    {
                                        importRowData.DepartmentName = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 9:
                                    {
                                        importRowData.DepartmentContactPerson = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 10:
                                    {
                                        importRowData.DepartmentPhone1 = row.GetCell(j).ToString();
                                        break;
                                    }
                                case 11:
                                    {
                                        importRowData.DepartmentPhone2 = row.GetCell(j).ToString();
                                        break;
                                    }
                            }
                        }
                    }//end for loop cell
                    caseInfoImportExportDto.Add(importRowData);

                } //end for loo rows 
                return caseInfoImportExportDto;
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }
    }
}
