using Godot;

public partial class Paleta : CharacterBody2D
{
    [Export] public float Velocidad = 400f;   // píxeles por segundo

    public override void _PhysicsProcess(double delta)
    {
        // -1 = arriba, 1 = abajo, 0 = quieta
        float direccion = Input.GetAxis("ui_up", "ui_down");

        Velocity = new Vector2(0, direccion * Velocidad);
        MoveAndSlide();

        // Evita que la paleta salga de la pantalla
        float altoPantalla = GetViewportRect().Size.Y;
        Position = new Vector2(
            Position.X,
            Mathf.Clamp(Position.Y, 55, altoPantalla - 55)
        );
    }
}