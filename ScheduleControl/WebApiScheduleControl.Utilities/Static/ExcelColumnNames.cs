namespace WebApiScheduleControl.Utilities.Static
{
    public class ExcelColumnNames
    {
        public static List<TableColumn> GetColumns(IEnumerable<(string ColumnName, string PropertyName)> columnsProperties)
        {
            var columns = new List<TableColumn>();

            foreach (var (ColumnName, PropertyName) in columnsProperties)
            {
                var column = new TableColumn()
                {
                    Label = ColumnName,
                    PropertyName = PropertyName
                };

                columns.Add(column);
            }

            return columns;
        }

        #region ColumnsHoliday
        public static List<(string ColumnName, string PropertyName)> GetColumnsHoliday()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "HolidayName"),
                ("FECHA FESTIVO", "HolidayDate"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateHoliday")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsNameAnnualLeaveBalance
        public static List<(string ColumnName, string PropertyName)> GetColumnsIAnnuaLeaveBalanceApplication()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "FullName"),
                ("AÑO", "Anyo"),
                ("VACACIONES", "DaysAvailable"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateAnnualLeaveBalance")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsVacation
        public static List<(string ColumnName, string PropertyName)> GetColumnsVacation()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "FullName"),
                ("DESDE", "StartDate"),
                ("HASTA", "EndDate"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateVacation")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsSigningUp
        public static List<(string ColumnName, string PropertyName)> GetColumnsSigningUp()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "FullName"),
                ("FECHA FICHAJE", "SigningDateTime"),
                ("FICHAJE POR", "ClockCreateBy"),
                ("TIPO ENTRADA", "Type"),
                ("PROVINCIA", "Province"),
                ("POBLACION", "Community"),
                ("CALLE", "Street"),
                ("CAUSA", "Cause"),
            };

            return columnsProperties;
        }
        #endregion
    }
}
