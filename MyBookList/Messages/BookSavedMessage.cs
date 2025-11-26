using CommunityToolkit.Mvvm.Messaging.Messages;
using MyBookList.Models;

namespace MyBookList.Messages;

public class BookSavedMessage : ValueChangedMessage<SavedBook>
{
    public BookSavedMessage(SavedBook value) : base(value) { }
}
