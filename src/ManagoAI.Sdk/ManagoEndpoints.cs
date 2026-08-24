namespace ManagoAI.Sdk;

public static class ManagoEndpoints
{
    public static class Contacts
    {
        public const string Upsert = "contact/upsert";
        public const string BatchUpsert = "contact/batchupsertv2";
        public const string Delete = "contact/delete";
        public const string BatchDelete = "contact/batchDelete";
        public const string HasContact = "contact/hasContact";
        public const string Basic = "contact/basic";
        public const string BasicById = "contact/basicById";
        public const string Tags = "contact/tags";
        public const string AddFile = "contact/addFile";
    }

    public static class Email
    {
        public const string Send = "email/sendEmail";
        public const string SendTransactional = "email/transactional/send";
        public const string Upsert = "email/upsert";
        public const string SendConfirmation = "email/sendConfirmation";
        public const string MassConversationList = "email/massConversationList";
        public const string ConversationStatistics = "email/conversationStatistics";
        public const string MessageStatistics = "email/messageStatistics";
        public const string GlobalConversationStatistics = "email/globalConversationStatistics";
    }

    public static class Messaging
    {
        public const string Send = "messaging/send";
        public const string SendTransactional = "messaging/transactional/send";
    }
}
