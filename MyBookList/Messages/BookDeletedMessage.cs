using CommunityToolkit.Mvvm.Messaging.Messages;
using MyBookList.Models;

namespace MyBookList.Messages;

public class BookDeletedMessage : ValueChangedMessage<SavedBook>
{
    public BookDeletedMessage(SavedBook value) : base(value) { }
}
