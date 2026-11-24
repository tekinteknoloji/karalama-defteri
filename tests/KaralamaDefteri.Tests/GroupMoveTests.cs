using Xunit;

namespace KaralamaDefteri.Tests;

public sealed class GroupMoveTests
{
    [Fact]
    public void MovingExistingGroupPreservesNotesPicturesAndSubgroupsThroughSync()
    {
        var root = Directory.CreateTempSubdirectory("group-move-");
        try
        {
            using var first = new NoteStore(Path.Combine(root.FullName, "first.db"));
            using var second = new NoteStore(Path.Combine(root.FullName, "second.db"));
            var parent = first.GetOrCreateGroup("Butkon");
            var moved = first.GetOrCreateGroup("n8n");
            var source = first.Groups().Single(group => group.Id == moved);
            var child = first.CreateSubgroup("İş akışları", source);
            var note = first.Create("İçerik korunur", moved);
            var childNote = first.Create("Alt grubun notu", child);
            byte[] png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jRZkAAAAASUVORK5CYII=");
            var picture = first.InsertPicture(note.Id, new Picture("image/png", png, png, 1, 1, "deneme.png"));
            note.Content += $"\n[[resim:{picture}]]";
            first.SaveWithPictures(note);
            var folder = Path.Combine(root.FullName, "sync");
            const string password = "only-test-group-move";
            first.SyncFolder(folder, password);
            second.SyncFolder(folder, password);

            var before = first.MoveGroup(moved, parent);
            Assert.Null(before.ParentUuid);
            Assert.Equal(first.Groups().Single(group => group.Id == parent).Uuid,
                first.Groups().Single(group => group.Id == moved).ParentUuid);
            Assert.Equal(source.Uuid, first.Groups().Single(group => group.Id == child).ParentUuid);
            Assert.Equal(moved, first.Get(note.Id)!.GroupId);
            Assert.Equal(child, first.Get(childNote.Id)!.GroupId);
            Assert.Equal(png, first.GetPicture(note.Id, picture)!.Bytes);
            Assert.False(first.CanMoveGroup(moved, moved));
            Assert.False(first.CanMoveGroup(parent, child));
            Assert.Throws<InvalidOperationException>(() => first.MoveGroup(parent, child));

            first.SyncFolder(folder, password);
            second.SyncFolder(folder, password);
            var remoteGroup = second.Groups().Single(group => group.Uuid == source.Uuid);
            Assert.Equal(first.Groups().Single(group => group.Id == parent).Uuid, remoteGroup.ParentUuid);
            var remoteNote = second.Get(second.Search("İçerik", 0, null).Single().Id)!;
            Assert.Equal(note.Uuid, remoteNote.Uuid);
            Assert.Equal(remoteGroup.Id, remoteNote.GroupId);
            Assert.Equal(png, second.GetFirstPicture(remoteNote.Id)!.Bytes);

            first.MoveGroup(moved, null);
            Assert.Null(first.Groups().Single(group => group.Id == moved).ParentUuid);
            Assert.Equal(moved, first.Get(note.Id)!.GroupId);
            Assert.Equal(png, first.GetPicture(note.Id, picture)!.Bytes);
        }
        finally { Directory.Delete(root.FullName, true); }
    }
}
