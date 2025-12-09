namespace ET.Api.Services
{
  using System;
  using System.Collections.Generic;
  using System.Data;

  public static class ExportService
  {
    public static byte[] ConvertListToByteArray<T>(IList<T> list, string reportName)
    {
      var ee = new Singular.Data.ExcelExporter();
      ee.PopulateData(ToDataTable(list), reportName);
      var ms = ee.GetStream();

      return ms.ToArray();
    }

    public static DataTable ToDataTable<T>(this IList<T> list)
    {
      Type elementType = typeof(T);
      DataTable dataTable = new DataTable();

      foreach (var propInfo in elementType.GetProperties())
      {
        dataTable.Columns.Add(propInfo.Name, propInfo.PropertyType);
      }

      foreach (T item in list)
      {
        DataRow row = dataTable.NewRow();
        foreach (var propInfo in elementType.GetProperties())
        {
          row[propInfo.Name] = propInfo.GetValue(item, null);
        }

        dataTable.Rows.Add(row);
      }

      return dataTable;
    }
  }
}