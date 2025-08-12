namespace WebApiScheduleControl.Utilities.Static
{
    public static class StateHelper
    {
        public static string GetState(int state)
        {
            if (state == (int)StateTypes.Deleted)
                return "Eliminado";
            else if (state == (int)StateTypes.Active)
                return "Activo";
            else
                return "Inactivo";
        }
    }
}
