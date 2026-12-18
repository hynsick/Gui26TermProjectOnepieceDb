using Gui26TermProjectOnepieceDb.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gui26TermProjectOnepieceDb.Repository
{
    public interface IOnePieceRepository
    {
        List<OnePiece> GetAll();
        void Add(OnePiece onePiece);
        void Update(OnePiece onePiece);
        void Remove(int id);

    }
}
