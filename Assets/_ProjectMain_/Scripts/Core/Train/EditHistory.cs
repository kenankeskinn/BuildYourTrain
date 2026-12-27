using BuildYourTrain.Core.DataStructures;

namespace BuildYourTrain.Core
{
    public class EditHistory<T>
    {
        private readonly Stack<T> undoStack = new Stack<T>();
        private readonly Stack<T> redoStack = new Stack<T>();

        public bool CanUndo => !undoStack.IsEmpty();
        public bool CanRedo => !redoStack.IsEmpty();

        public void Record(T previous)
        {
            undoStack.Push(previous);
            redoStack.Clear();
        }

        public T Undo(T current)
        {
            T previous = undoStack.Pop();
            redoStack.Push(current);
            return previous;
        }

        public T Redo(T current)
        {
            T next = redoStack.Pop();
            undoStack.Push(current);
            return next;
        }

        public void Clear()
        {
            undoStack.Clear();
            redoStack.Clear();
        }
    }
}
