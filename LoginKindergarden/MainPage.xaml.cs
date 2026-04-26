
using System.Text.RegularExpressions;
namespace LoginKindergarden
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }
        public static bool IsValidUsername(string username)
        {
            string pattern = @"\w{4,10}$";
            return Regex.IsMatch(username, pattern);
        }
        public static bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9]+@[a-zA-Z]+\.[a-zA-Z]+$";
            return Regex.IsMatch(email, pattern);
        }
        public static bool IsValidPassword(string password)
        {
            string pattern = @"^\w{6,}$";
            return Regex.IsMatch(password, pattern);
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string usernameOrEmail = UsernameEntry.Text;
            string password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(usernameOrEmail))
            {
                await DisplayAlert("שגיאה", "שם משתמש/אימייל אינו יכול להיות ריק.", "אישור");
                return;
            }

            
            if (usernameOrEmail.Length < 3)
            {
                await DisplayAlert("שגיאה", "שם המשתמש/אימייל חייב להכיל לפחות 3 תווים.", "אישור");
                return;
            }

           
            if (usernameOrEmail.Contains("@"))
            {
             
                if (!IsValidEmail(usernameOrEmail))
                {
                    await DisplayAlert("שגיאה", "מיקום הנקודה באימייל אינו תקין.", "אישור");
                    return;
                }
            }
            else
            {

                if (usernameOrEmail.Contains(" "))
                {
                    {
                        await DisplayAlert("שגיאה", "שם המשתמש אינו יכול להכיל רווח.", "אישור");
                        return;
                    }

                }
                if (!IsValidUsername(usernameOrEmail))
                {
                    {
                        await DisplayAlert("שגיאה", "שם המשתמש אינו תקין.", "אישור");
                        return;
                    }

                }
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("שגיאה", "הסיסמה אינה יכולה להיות ריקה.", "אישור");
                return;
            }

            if (!IsValidPassword(password))
            {
                await DisplayAlert("שגיאה", "הסיסמה חייבת להיות באורך של 6 תווים ומעלה.", "אישור");
                return;
            }

            await DisplayAlert("הצלחה", "ההתחברות בוצעה בהצלחה!", "המשך");
        }
    }

}


