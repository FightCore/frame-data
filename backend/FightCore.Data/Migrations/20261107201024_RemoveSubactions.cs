using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FightCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSubactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auto_cancel_commands");

            migrationBuilder.DropTable(
                name: "body_state_commands");

            migrationBuilder.DropTable(
                name: "hitbox_commands");

            migrationBuilder.DropTable(
                name: "move_subactions");

            migrationBuilder.DropTable(
                name: "partial_bodystate_commands");

            migrationBuilder.DropTable(
                name: "pointer_commands");

            migrationBuilder.DropTable(
                name: "start_loop_commands");

            migrationBuilder.DropTable(
                name: "subaction_header");

            migrationBuilder.DropTable(
                name: "throw_commands");

            migrationBuilder.DropTable(
                name: "timer_commands");

            migrationBuilder.DropTable(
                name: "unsolved_commands");

            migrationBuilder.DropTable(
                name: "visibility_commands");

            migrationBuilder.DropTable(
                name: "script_commands");

            migrationBuilder.DropTable(
                name: "subactions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "subactions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    character_id = table.Column<long>(type: "bigint", nullable: false),
                    index = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_subactions", x => x.id);
                    table.ForeignKey(
                        name: "fk_subactions_characters_character_id",
                        column: x => x.character_id,
                        principalTable: "characters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "move_subactions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    move_id = table.Column<long>(type: "bigint", nullable: false),
                    subaction_id = table.Column<long>(type: "bigint", nullable: false),
                    frame = table.Column<int>(type: "integer", nullable: false),
                    match_type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_move_subactions", x => x.id);
                    table.ForeignKey(
                        name: "fk_move_subactions_moves_move_id",
                        column: x => x.move_id,
                        principalTable: "moves",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_move_subactions_subactions_subaction_id",
                        column: x => x.subaction_id,
                        principalTable: "subactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "script_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    display_name = table.Column<string>(type: "text", nullable: true),
                    hex_string = table.Column<string>(type: "text", nullable: true),
                    length = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    order = table.Column<int>(type: "integer", nullable: false),
                    subaction_id = table.Column<long>(type: "bigint", nullable: true),
                    type = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_script_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_script_commands_subactions_subaction_id",
                        column: x => x.subaction_id,
                        principalTable: "subactions",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "subaction_header",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    subaction_id = table.Column<long>(type: "bigint", nullable: false),
                    script_offset = table.Column<long>(type: "bigint", nullable: false),
                    string_offset = table.Column<long>(type: "bigint", nullable: false),
                    unknown1offset = table.Column<long>(type: "bigint", nullable: false),
                    unknown2offset = table.Column<long>(type: "bigint", nullable: false),
                    unknown3flags = table.Column<long>(type: "bigint", nullable: false),
                    unknown4offset = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_subaction_header", x => x.id);
                    table.ForeignKey(
                        name: "fk_subaction_header_subactions_subaction_id",
                        column: x => x.subaction_id,
                        principalTable: "subactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "auto_cancel_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    auto_cancel_enabled = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auto_cancel_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_auto_cancel_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "body_state_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    body_type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_body_state_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_body_state_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hitbox_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    angle = table.Column<int>(type: "integer", nullable: false),
                    base_knockback = table.Column<int>(type: "integer", nullable: false),
                    bone_id = table.Column<int>(type: "integer", nullable: false),
                    damage = table.Column<int>(type: "integer", nullable: false),
                    element = table.Column<int>(type: "integer", nullable: false),
                    hitbox_id = table.Column<int>(type: "integer", nullable: false),
                    hits_air = table.Column<bool>(type: "boolean", nullable: false),
                    hits_ground = table.Column<bool>(type: "boolean", nullable: false),
                    hurtbox_interaction = table.Column<int>(type: "integer", nullable: false),
                    knockback_growth = table.Column<int>(type: "integer", nullable: false),
                    sfx = table.Column<int>(type: "integer", nullable: false),
                    shield_damage = table.Column<int>(type: "integer", nullable: false),
                    size = table.Column<int>(type: "integer", nullable: false),
                    unknown0 = table.Column<int>(type: "integer", nullable: false),
                    unknown_q = table.Column<int>(type: "integer", nullable: false),
                    unknown_r = table.Column<int>(type: "integer", nullable: false),
                    unknown_v = table.Column<int>(type: "integer", nullable: false),
                    weight_dependant_knockback = table.Column<int>(type: "integer", nullable: false),
                    x_offset = table.Column<int>(type: "integer", nullable: false),
                    y_offset = table.Column<int>(type: "integer", nullable: false),
                    z_offset = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hitbox_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_hitbox_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "partial_bodystate_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    bone = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_partial_bodystate_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_partial_bodystate_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pointer_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    pointer = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pointer_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_pointer_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "start_loop_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    iterations = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_start_loop_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_start_loop_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "throw_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    angle = table.Column<int>(type: "integer", nullable: false),
                    base_knockback = table.Column<int>(type: "integer", nullable: false),
                    damage = table.Column<int>(type: "integer", nullable: false),
                    knockback_growth = table.Column<int>(type: "integer", nullable: false),
                    throw_element = table.Column<int>(type: "integer", nullable: false),
                    throw_type = table.Column<int>(type: "integer", nullable: false),
                    weight_dependant_knockback = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_throw_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_throw_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "timer_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    frames = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_timer_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_timer_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "unsolved_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unsolved_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_unsolved_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "visibility_commands",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    visibility = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_visibility_commands", x => x.id);
                    table.ForeignKey(
                        name: "fk_visibility_commands_script_commands_id",
                        column: x => x.id,
                        principalTable: "script_commands",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_move_subactions_move_id",
                table: "move_subactions",
                column: "move_id");

            migrationBuilder.CreateIndex(
                name: "ix_move_subactions_subaction_id",
                table: "move_subactions",
                column: "subaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_script_commands_subaction_id",
                table: "script_commands",
                column: "subaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_subaction_header_subaction_id",
                table: "subaction_header",
                column: "subaction_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_subactions_character_id",
                table: "subactions",
                column: "character_id");
        }
    }
}
