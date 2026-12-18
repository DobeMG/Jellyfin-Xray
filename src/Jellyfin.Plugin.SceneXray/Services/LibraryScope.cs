using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;

namespace Jellyfin.Plugin.SceneXray.Services;

/// <summary>Turns the libraries picked on the settings page into ids an item query can filter on.</summary>
internal static class LibraryScope
{
    /// <summary>
    /// The ids to put in <see cref="InternalItemsQuery.TopParentIds"/> for the given libraries. The
    /// settings page saves each library's own (CollectionFolder) id, but Jellyfin files an item under
    /// the physical folder it lives in, so the library's id alone matches nothing: add its folders.
    /// </summary>
    public static Guid[] TopParentIds(ILibraryManager library, IEnumerable<string> libraryIds)
    {
        var ids = new HashSet<Guid>();
        foreach (var text in libraryIds)
        {
            if (!Guid.TryParse(text, out var id))
            {
                continue;
            }

            ids.Add(id);
            if (library.GetItemById(id) is CollectionFolder folder)
            {
                ids.UnionWith(folder.PhysicalFolderIds);
            }
        }

        return ids.ToArray();
    }
}
