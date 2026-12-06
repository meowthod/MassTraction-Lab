using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public partial class planet_manager : Node2D {
	const double G = 39.47841760435743;
	public struct planet {
		public double M;
		public double R;
		public double mu;
		public Vector2 pos;
		public Vector2 V;
	}
	public List<planet> _planets = new();	   // Список со старыми параметрами
	private List<planet> _planets_new = new(); // Список с новыми параметрами

	private double fps;

	private Vector2 dir;
	private Vector2 g;
	private int planets_count;
	private double accumulated_time = 0;
	public double timestep = 0.5; // Земных лет за реальную секунду
	public double dt = 0.00005; // Расчётов физики в единицу времени

	public override void _Ready() {
		_planets.Add(new planet{M=0.0,R=0.035,mu=G,pos=new Vector2(0,0),V=new Vector2(0,0)});
		_planets.Add(new planet{M=0.0,R=0.035,mu=G,pos=new Vector2(10,0),V=new Vector2(0,0.1f)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(0.7f,0),V=new Vector2(0,5)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(0.75f,0),V=new Vector2(0,5)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(0.65f,0),V=new Vector2(0,5)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(0,-2),V=new Vector2(2,0)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(0,2),V=new Vector2(-2,0)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(1.4f,-2),V=new Vector2(2,0)});
		_planets.Add(new planet{M=0.0,R=0.005,mu=0.00001,pos=new Vector2(1.4f,2),V=new Vector2(-2,0)});
		_planets.Add(new planet{M=0.0,R=0.01,mu=1,pos=new Vector2(1.4f,0),V=new Vector2(0,-5)});
		// По другому пока никак)) Прямо сейчас делаю UI адекватный
	}
	public override void _Process(double delta) {
		planets_count = _planets.Count;
		if (timestep != 0) {
			_planets_new = new List<planet>(_planets);
			accumulated_time += delta * timestep;
			while (accumulated_time >= dt) {
				Span<planet> planets = CollectionsMarshal.AsSpan(_planets);
				Span<planet> planets_new = CollectionsMarshal.AsSpan(_planets_new);
				accumulated_time -= dt;
				for (int curr = 0; curr < planets_count; curr++) { // Внешний цикл
					ref readonly planet now = ref planets[curr];
					ref planet upd = ref planets_new[curr];
					for (int targ = 0; targ < planets_count; targ++) { // Внутренний цикл
						if (targ == curr) continue;
						ref readonly planet to = ref planets[targ];
						dir = to.pos - now.pos;
						if (dir.Length() < now.R + to.R) {}
						g = dir.Normalized() * (float)(to.mu / dir.LengthSquared() * dt);
						upd.V += g;
					} upd.pos += new Vector2(upd.V.X * (float)dt, upd.V.Y * (float)dt);
				} _planets = new List<planet>(_planets_new);
			} // Конец самого цикла
		} else accumulated_time = 0;
		fps = 1.0 / delta;
	}
	private void update() {
		var label = GetNode<Label>("camera/UI/debug");
		var label2 = GetNode<Label>("camera/UI/parameters");
		var camera = GetNode<Camera2D>("camera");
		string text = $"[Debug parameters]\nFPS: {fps}\nPosition: {camera.Position}\nRotate: {camera.Rotation}";
		string parameters = "[Planets info]";
		for (int i = 0; i < planets_count; i++) {
			parameters += $"\n[planet {i}] pos: {_planets[i].pos}\nV: {_planets[i].V}";
			new_pos(i);
		}
		label.Text = text;
		label2.Text = parameters;
	}
	private void new_pos(int i) {
		var body = GetNode<Sprite2D>($"{i}");
		body.Position = new Vector2(_planets[i].pos.X * 10, _planets[i].pos.Y * 10);
	}
	private void delete(int i) {
		var body = GetNode<Sprite2D>($"{i}");
		_planets.RemoveAt(i);
		this.RemoveChild(body);
	}
}

/*
Тело				GM, км³/с²		M, масс Солнца		μ, а.е.³/год²
Солнце				132 712 440 041,28	1				39,47841760
Юпитер (система)	126 712 764,10	9,54791910·10⁻⁴		0,0376936737
Сатурн (система)	37 940 584,84	2,85885670·10⁻⁴		0,0112863139
Нептун (система)	6 836 527,10	5,15138377·10⁻⁵		0,0020336848
Уран (система)		5 794 556,40	4,36624961·10⁻⁵		0,0017237263
Земля+Луна (EMB)	403 503,24		3,04043265·10⁻⁶		1,20031470·10⁻⁴
Земля				398 600,44		3,00348962·10⁻⁶		1,18573017·10⁻⁴
Венера				324 858,59		2,44783829·10⁻⁶		9,66367822·10⁻⁵
Марс (система)		42 828,38		3,22715608·10⁻⁷		1,27403016·10⁻⁵
Меркурий			22 031,87		1,66012083·10⁻⁷		6,55389432·10⁻⁶
Луна				4 902,80		3,69430335·10⁻⁸		1,45845250·10⁻⁶
Плутон (система)	975,50			7,35047897·10⁻⁹		2,90185278·10⁻⁷
Церера				62,629			4,71914313·10⁻¹⁰		1,86304303·10⁻⁸

Планета		r ср		r ап		r пер		v ср			v ап			v пер
Меркурий	0,38709927	0,46670079	0,30749775	10,0985841778	8,1971370264	12,4411001144
Венера		0,72333566	0,72823750	0,71843382	7,3875720250	7,3376770074	7,4378063207
Земля		1,00000261	1,01671388	0,98329134	6,2830584421	6,1789236468	6,3889482446
Марс		1,52371034	1,66601590	1,38140478	5,0900313680	4,6349106479	5,5898422418
Юпитер		5,20288700	5,45463514	4,95113886	2,7545424476	2,6243343787	2,8912108751
Сатурн		9,53667594	10,05033838	9,02301350	2,0345724217	1,9277850815	2,1472751183
Уран		19,18916464	20,09599544	18,28233384	1,4343119989	1,3680585586	1,5037740141
Нептун		30,06992276	30,32823783	29,81160769	1,1457912723	1,1359902920	1,1556768125
*/
