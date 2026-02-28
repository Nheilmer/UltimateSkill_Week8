using Unity.VisualScripting;
using UnityEngine;

public class Commands : MonoBehaviour
{
    public class NormalShootCommand : ICommand {
        public Player player;

        public NormalShootCommand(Player player) {
            this.player = player;
        }

        public void Execute() {
            player.ShootNormalSkill();
        }
    }

    public class UltiShootCommand : ICommand {
        public Player player;

        public UltiShootCommand(Player player) {
            this.player = player;
        }

        public void Execute() {
            player.ShootUltiSkill();
        }
    }

    public class MoveCommand : ICommand {
        public Player player;
        public MoveCommand(Player player) {
            this.player = player;
        }

        public void Execute() {
            player.MovePlayer();
        }
    }
}
