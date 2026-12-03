using ConsoleEngine;
using ConsoleRpgGame;

var game = new SceneGame(72, 24, new TitleScene());
game.ShowStats = false;
game.Run();
