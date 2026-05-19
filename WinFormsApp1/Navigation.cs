using System;

namespace WinFormsApp1
{
    public static class Navigation
    {
        public static void ToTours() => new ToursForm().ShowDialog();
        public static void ToClients() => new ClientsForm().ShowDialog();
        public static void ToRequests() => new RequestsForm().ShowDialog();
        public static void ToReports() => new Form6().ShowDialog();
    }
}
