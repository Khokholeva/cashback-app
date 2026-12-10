using System;
using System.Collections.Generic;
using System.Text;

namespace cashback_maui
{
    public interface IBackButtonInterceptor
    {
        // Возвращает true, если мы перехватили нажатие (например, показали диалог и отменили выход).
        // Возвращает false, если можно спокойно идти назад.
        Task<bool> OnBackButtonPressedAsync();
    }
}
