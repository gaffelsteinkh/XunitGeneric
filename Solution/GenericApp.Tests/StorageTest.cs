namespace GenericApp.Tests;

    public class StorageTest
{
    [Fact]
    public void StorageShouldAddItemToList()
    {
        // Arrange
        Storage<string> storageString = new();
        // Act
        string result = storageString.Add("TestSubject1");
        string indexOneTest = storageString.GetByIndex(0);
        // Assert
        Assert.Equal(indexOneTest, result);
    }
}


