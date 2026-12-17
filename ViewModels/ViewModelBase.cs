using ReactiveUI;
using System;
using System.Reactive.Disposables;

namespace BookTrack.ViewModels
{
    public abstract class ViewModelBase : ReactiveObject, IDisposable
    {
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        public virtual void Dispose()
        {
            _subscriptions.Dispose();
        }

        protected void Track(IDisposable? disposable)
        {
            if(disposable != null)
                _subscriptions.Add(disposable);
        }
    }
}
