using System;
using System.Collections.Generic;

namespace SmartStudy
{
    class HistoryManager
    {
        private Stack<string> undoStack = new Stack<string>();
        private Stack<string> redoStack = new Stack<string>();
        private string current = "";

        public int UndoCount { get { return undoStack.Count; } }
        public int RedoCount { get { return redoStack.Count; } }
        public string Current { get { return current; } }

        public bool CanUndo() { return undoStack.Count > 0; }
        public bool CanRedo() { return redoStack.Count > 0; }

        public void Push(string newState)
        {
            undoStack.Push(current);
            current = newState;
            redoStack.Clear();
        }

        public string? Undo()
        {
            if (undoStack.Count == 0)
            {
                Console.WriteLine("Nothing to undo.");
                return null;
            }

            redoStack.Push(current);
            current = undoStack.Pop();
            return current;
        }

        public string? Redo()
        {
            if (redoStack.Count == 0)
            {
                Console.WriteLine("Nothing to redo.");
                return null;
            }

            undoStack.Push(current);
            current = redoStack.Pop();
            return current;
        }

        public void Clear()
        {
            undoStack.Clear();
            redoStack.Clear();
            current = "";
        }

        public void PrintHistory()
        {
            Console.WriteLine("Current: " + (current == "" ? "(empty)" : current));

            if (undoStack.Count == 0)
            {
                Console.WriteLine("Undo history is empty.");
                return;
            }

            Console.WriteLine("Undo history:");
            foreach (string state in undoStack)
            {
                Console.WriteLine("  - " + (state == "" ? "(empty)" : state));
            }
        }
    }
}
