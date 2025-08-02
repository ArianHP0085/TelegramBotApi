using System.ComponentModel.DataAnnotations;


namespace TelegramBotApi.Data
{
    public class File
    {
        [Key]
        public int Id { get; set; }  // کلید اصلی دیتابیس
        [Required]
        [MaxLength(100)]
        public string? FileId { get; set; }  // شناسه فایل تلگرام (FileId)
        public long FileSize { get; set; }  // حجم فایل به بایت (اختیاری)
        public DateTime UploadedAt { get; set; }  // زمان آپلود
        public long ChatId { get; set; }  // شناسه چت یا کاربر ارسال کننده


        public int UserId { get; set; } // FK به جدول کاربران
        
        public TelegramUser User { get; set; }
    }
}

