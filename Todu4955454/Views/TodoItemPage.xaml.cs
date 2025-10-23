using Todu4955454.Data;
using Todu4955454.Models;
using Microsoft.Maui.Controls;
namespace Todu4955454.Views;


    [QueryProperty("Item", "Item")]
    public partial class TodoItemPage : ContentPage
    {
                public TodoItem Item
                {
                    get => BindingContext as TodoItem;
                    set => BindingContext = value;
                }

                TodoItemDatabase database;

                // Constructor que usa Inyección de Dependencias (DI) para obtener la instancia de la base de datos.
                public TodoItemPage(TodoItemDatabase todoItemDatabase)
                {
                    InitializeComponent();
                    database = todoItemDatabase;
                }

                // --- Controladores de Eventos de Botones ---

                async void OnSaveClicked(object sender, EventArgs e)
                {
                    // Validación: El nombre no puede estar vacío.
                    if (string.IsNullOrWhiteSpace(Item.Name))
                    {
                        await DisplayAlert("Name Required", "Please enter a name for the todo item.", "OK");
                        return;
                    }

                    // Guarda o actualiza el elemento en la base de datos.
                    await database.SaveItemAsync(Item);

                    // Navega hacia atrás.
                    await Shell.Current.GoToAsync("..");
                }

                async void OnDeleteClicked(object sender, EventArgs e)
                {
                    // Evita intentar borrar un elemento que nunca se ha guardado (ID == 0).
                    if (Item.ID == 0)
                        return;

                    // Elimina el elemento de la base de datos.
                    await database.DeleteItemAsync(Item);

                    // Navega hacia atrás.
                    await Shell.Current.GoToAsync("..");
                }

                async void OnCancelClicked(object sender, EventArgs e)
                {
                    // Simplemente navega hacia atrás.
                    await Shell.Current.GoToAsync("..");
                }
    }