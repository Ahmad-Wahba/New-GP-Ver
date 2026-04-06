using Re3ayaPlus.Domain.Common;
using Re3ayaPlus.Domain.Enums;

namespace Re3ayaPlus.Domain.Entities;

public class ChatMessage : BaseEntity
{
    public string SenderId { get; private set; } = null!;
    public string ReceiverId { get; private set; } = null!;
    public string? Text { get; private set; }
    public string? MediaUrl { get; private set; }
    public MediaType? MediaType { get; private set; }
    public bool IsRead { get; private set; } = false;

    private ChatMessage() { }

    public static ChatMessage Create(
        string senderId, string receiverId,
        string? text, string? mediaUrl, MediaType? mediaType)
    {
        if (string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(mediaUrl))
            throw new ArgumentException("Message must have text or media.");

        return new ChatMessage
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Text = text,
            MediaUrl = mediaUrl,
            MediaType = mediaType
        };
    }

    public void MarkRead()
    {
        IsRead = true;
        SetUpdatedAt();
    }
}