namespace AddisEatsNew.Api.Models.Notifications
        {
            public record EmailMessages
            (
                string To,
                 string Subject,
                  string HtmlBody,
                   string TextBody

            );
        }
