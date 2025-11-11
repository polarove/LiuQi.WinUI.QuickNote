using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace LiuQi.WinUI.QuickNote.Model
{
    public class Notes
    {
        public ObservableCollection<Note> Members { get; set; } = [];

        public Notes()
        {
            LoadNotes();
        }

        private async void LoadNotes()
        {
            Members.Clear();
            // Get the folder where the notes are stored.
            await GetFilesInFolderAsync(ApplicationData.Current.LocalFolder);
        }

        private async Task GetFilesInFolderAsync(StorageFolder folder)
        {
            // Each StorageItem can be either a folder or a file.
            IReadOnlyList<IStorageItem> storageItems = await folder.GetItemsAsync();
            foreach (IStorageItem item in storageItems)
            {
                if (item.IsOfType(StorageItemTypes.Folder))
                {
                    // Recursively get items from subfolders.
                    await GetFilesInFolderAsync((StorageFolder)item);
                }
                else if (item.IsOfType(StorageItemTypes.File))
                {
                    StorageFile file = (StorageFile)item;
                    Note note = new()
                    {
                        Filename = file.Name,
                        Text = await FileIO.ReadTextAsync(file),
                        Date = file.DateCreated.DateTime
                    };
                    Members.Add(note);
                }
            }
        }
    }
}
