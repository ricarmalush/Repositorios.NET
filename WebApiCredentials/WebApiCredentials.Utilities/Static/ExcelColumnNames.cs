namespace WebApiCredentials.Utilities.Static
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

        #region ColumnsCountries
        public static List<(string ColumnName, string PropertyName)> GetColumnsCountries()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "Name"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateCountry")
            };

            return columnsProperties;
        }
        #endregion
        #region ColumnsProvinces
        public static List<(string ColumnName, string PropertyName)> GetColumnsProvinces()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("PAIS", "CountryName"),
                ("PROVINCIA", "ProvinceName"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateProvince")
            };

            return columnsProperties;
            #endregion
        }

        #region ColumnsCommunities
        public static List<(string ColumnName, string PropertyName)> GetColumnsCommunities()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("PAIS", "CountryName"),
                ("PROVINCIA", "ProvinceName"),
                ("Comunidad", "CommunityName"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateCommunity")
            };

            return columnsProperties;
            #endregion
        }

        #region ColumnsDepartments
        public static List<(string ColumnName, string PropertyName)> GetColumnsDepartments()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("Id", "DepartmentId"),
                ("Departamento", "Name"),
                ("Estado", "StateDepartment"),
            };

            return columnsProperties;
            #endregion
        }
        #region ColumnsDocumentType
        public static List<(string ColumnName, string PropertyName)> GetColumnsDocumentType()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "Name"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateDocumentType")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsCompany
        public static List<(string ColumnName, string PropertyName)> GetColumnsCompany()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "CompanyName"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateCompany")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsRoles
        public static List<(string ColumnName, string PropertyName)> GetColumnsRoles()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "Name"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateRole")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsUsers
        public static List<(string ColumnName, string PropertyName)> GetColumnsUsers()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "Name"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateUser")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsMenu
        public static List<(string ColumnName, string PropertyName)> GetColumnsMenu()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "Name"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateUser")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsMenu
        public static List<(string ColumnName, string PropertyName)> GetColumnsMenuRoles()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("MENUS", "Menu.Name"),
                ("ROLES", "roleName"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "state")
            };

            return columnsProperties;
        }
        #endregion

        #region ColumnsUserCompanies
        public static List<(string ColumnName, string PropertyName)> GetColumnsUserCompanies()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "Name"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateUser")
            };

            return columnsProperties;
        }
        #endregion
        #region ColumnsUserCompanies
        public static List<(string ColumnName, string PropertyName)> GetColumnsUserRole()
        {
            var columnsProperties = new List<(string ColumnName, string PropertyName)>
            {
                ("NOMBRE", "User"),
                ("FECHA DE CREACIÓN", "AuditCreateDate"),
                ("ESTADO", "StateUserRole")
            };

            return columnsProperties;
        }
        #endregion
    }
}
