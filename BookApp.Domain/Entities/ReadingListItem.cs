using BookApp.Domain.Enums;

namespace BookApp.Domain.Entities;

public class ReadingListItem
{
    private ReadingListItem()
    {
    }

    public int ReadingListId { get; private set; }
    public ReadingList ReadingList { get; private set; } = null!;

    public int BookId { get; private set; }
    public Book Book { get; private set; } = null!;

    public ReadingStatus Status { get; private set; }
    public int ProgressPercent { get; private set; }
    public DateTime AddedAt { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }

    private const int FullProgress = 100;

    public static Builder For(int bookId, DateTime addedAt) => new(bookId, addedAt);

    public void ChangeStatus(ReadingStatus status, DateTime changedAt)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown reading status.");
        }

        if (status == Status)
        {
            return;
        }

        switch (status)
        {
            case ReadingStatus.WantToRead:
                StartedAt = null;
                FinishedAt = null;
                ProgressPercent = 0;
                break;
            case ReadingStatus.Reading:
                StartedAt ??= changedAt;
                FinishedAt = null;
                if (ProgressPercent == FullProgress)
                {
                    ProgressPercent = 0;
                }
                break;
            case ReadingStatus.Finished:
                StartedAt ??= changedAt;
                FinishedAt = changedAt;
                ProgressPercent = FullProgress;
                break;
        }

        Status = status;
    }

    public void UpdateProgress(int percent, DateTime changedAt)
    {
        if (percent is < 0 or > FullProgress)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), percent, "Progress must be between 0 and 100.");
        }

        if (percent == FullProgress)
        {
            ChangeStatus(ReadingStatus.Finished, changedAt);
            return;
        }

        if (percent == 0 && Status == ReadingStatus.WantToRead)
        {
            return;
        }

        if (Status != ReadingStatus.Reading)
        {
            ChangeStatus(ReadingStatus.Reading, changedAt);
        }

        ProgressPercent = percent;
    }

    public class Builder
    {
        private readonly int _bookId;
        private readonly DateTime _addedAt;
        private ReadingStatus _status = ReadingStatus.WantToRead;
        private DateTime? _startedAt;
        private DateTime? _finishedAt;

        internal Builder(int bookId, DateTime addedAt)
        {
            _bookId = bookId;
            _addedAt = addedAt;
        }

        public Builder WithStatus(ReadingStatus status)
        {
            _status = status;
            return this;
        }

        public Builder StartedAt(DateTime startedAt)
        {
            _startedAt = startedAt;
            return this;
        }

        public Builder FinishedAt(DateTime finishedAt)
        {
            _finishedAt = finishedAt;
            return this;
        }

        public ReadingListItem Build()
        {
            if (_bookId <= 0)
            {
                throw new InvalidOperationException("A reading list item needs a book.");
            }

            if (!Enum.IsDefined(_status))
            {
                throw new InvalidOperationException($"Unknown reading status '{_status}'.");
            }

            if (_status == ReadingStatus.WantToRead && (_startedAt != null || _finishedAt != null))
            {
                throw new InvalidOperationException("A book you want to read cannot have a start or finish date.");
            }

            if (_status == ReadingStatus.Reading && _finishedAt != null)
            {
                throw new InvalidOperationException("A book you are reading cannot have a finish date.");
            }

            DateTime? startedAt = _status == ReadingStatus.WantToRead ? null : _startedAt ?? _addedAt;
            DateTime? finishedAt = _status == ReadingStatus.Finished ? _finishedAt ?? _addedAt : null;

            if (finishedAt < startedAt)
            {
                throw new InvalidOperationException("A book cannot be finished before it was started.");
            }

            return new ReadingListItem
            {
                BookId = _bookId,
                Status = _status,
                ProgressPercent = _status == ReadingStatus.Finished ? FullProgress : 0,
                AddedAt = _addedAt,
                StartedAt = startedAt,
                FinishedAt = finishedAt
            };
        }
    }
}
