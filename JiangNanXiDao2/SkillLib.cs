using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static JiangNanXiDao2.HeroCard;

namespace JiangNanXiDao2
{
    public static class SkillLib
    {
        internal static Dictionary<SkillEffect, Action<EventInfos>> SkillDatabase = new () 
        {
            { SkillEffect.DrawCard, DeawCard },
            { SkillEffect.Heal, Heal},
            { SkillEffect.Damage, Damage},
            { SkillEffect.HealAfterDamage, HealAfterDamage},
            { SkillEffect.AddMagnitude, AddMagnitude },
            { SkillEffect.Destory,Destroy}
        };

        internal static void Heal(EventInfos eventInfos) {
            foreach (PlayField heroField in eventInfos.targetField) {
                if (heroField.currentHero == null) continue;
                heroField.currentHero.currentEnergy += eventInfos.triggeredSkill.magnitude;
            }
        }

        internal static void HealAfterDamage(EventInfos eventInfos) {
            foreach (PlayField playField in eventInfos.targetField) {
                if (playField.currentHero == null) continue;
                playField.currentHero.currentEnergy -= eventInfos.triggeredSkill.magnitude;
                eventInfos.executeHero.currentEnergy += eventInfos.triggeredSkill.magnitude;
            }
        }
        internal static void Damage(EventInfos eventInfos)
        {
            int remainingDamage = eventInfos.triggeredSkill.magnitude;
            PlayField executeHeroField = ToolKits.GetPlayFieldByNo(eventInfos.executeHero.currentPosition.ownerPlayer, eventInfos.executeHero.currentPosition.FieldNo);
            if (Game.triggerFields.ContainsKey(executeHeroField)) {
                foreach (var triggerContext in Game.triggerFields[executeHeroField]) {
                    if (triggerContext.triggerSkill.skillEffect == SkillEffect.AddDamage) remainingDamage += triggerContext.triggerSkill.magnitude;
                }
            }
            
            foreach (PlayField playField in eventInfos.targetField) {
                int damageOnHero = remainingDamage;
                if (playField.currentHero == null) continue;
                if (Game.triggerFields.Keys.Contains(playField))
                {
                    foreach (var trigger in Game.triggerFields[playField])
                    {
                        if (trigger.triggerSkill.skillEffect == SkillEffect.Protect) damageOnHero -= trigger.triggerSkill.magnitude;
                        if (damageOnHero <= 0)
                        {
                            damageOnHero = 0;
                            break;
                        }
                    }
                }
                playField.currentHero.currentEnergy -= damageOnHero;

                if (playField.currentHero.currentEnergy <= 0)
                {
                    playField.currentHero.currentEnergy = 0;
                    HeroCard.HeroDown(playField, eventInfos.currentPlayer, eventInfos.counterPlayer);
                    return;
                }

                if (Game.triggerFields.ContainsKey(playField)) {
                    foreach (var trigger in Game.triggerFields[playField]) {
                        if (trigger.triggerSkill.skillEffect == SkillEffect.Damage) {
                            HeroCard.SkillInfo triggeredSkill = playField.currentHero.Skills.FirstOrDefault(s => s.skillEffect == SkillEffect.Damage);
                            if (triggeredSkill == null) continue;
                            List<PlayField> targetField = GetQuery(playField.currentHero, triggeredSkill.target.conditions, eventInfos.currentPlayer, eventInfos.counterPlayer);
                            EventInfos damageInfo = new EventInfos(eventInfos.currentPlayer, eventInfos.counterPlayer, triggeredSkill,playField.currentHero,targetField);
                            Damage(damageInfo);
                        }
                    }
                }
            }
        }

        internal static void DeawCard(EventInfos eventInfos) {
            List<HeroCard> drawedCards = new List<HeroCard>();
            for (int i = 0; i < eventInfos.triggeredSkill.magnitude; i++) {
                if (eventInfos.currentPlayer.cardDeck.Count <= 0) break;
                drawedCards.Add(eventInfos.currentPlayer.cardDeck[0]);
                eventInfos.currentPlayer.cardDeck.RemoveAt(0);
            }
            if (drawedCards.Count < eventInfos.triggeredSkill.magnitude) Console.WriteLine($"Drawed {drawedCards.Count}");
            eventInfos.currentPlayer.handHeroCard.AddRange(drawedCards);
        }


        internal static void AddMagnitude(EventInfos eventinfos)
        {
            foreach (PlayField fieldUnit in eventinfos.targetField) {
                if (fieldUnit.currentHero == null) continue;
                foreach (HeroCard.SkillInfo skill in fieldUnit.currentHero.Skills) {
                    if (skill.skillEffect == SkillEffect.Damage || skill.skillEffect == SkillEffect.Heal || skill.skillEffect == SkillEffect.HealAfterDamage) {
                        skill.magnitude += eventinfos.triggeredSkill.magnitude;
                    }
                }
            }
        }

        internal static void Destroy(EventInfos eventInfos) {
            foreach (PlayField fieldUnit in eventInfos.targetField) {
                if (fieldUnit.currentHero == null) continue;
                HeroCard.HeroDown(fieldUnit, eventInfos.currentPlayer,eventInfos.counterPlayer);
            }
        }
        internal static (HeroCard.SkillInfo triggeredSkill, bool isHeroHasSkill) GetTriggeredSkill(HeroCard triggeredHero, Trigger triggerEvent) {
            HeroCard.SkillInfo triggeredSkill = triggeredHero.Skills.FirstOrDefault(s => s.triggerPhrase == triggerEvent);
            bool isHeroHasSkill = false;
            if (triggeredSkill != null) isHeroHasSkill = true;

            return (triggeredSkill, isHeroHasSkill);
        }

        internal static int GetKey(PlayField playField, By selectfactor) => selectfactor switch
        {
            By.currentEnergy => playField.currentHero.currentEnergy,
            By.initEnergy => playField.currentHero.initEnergy,
            _ => throw new ArgumentOutOfRangeException(nameof(selectfactor))
        };

        // 计算左右两边的关系
        internal static bool ParseOP(double leftSide, double rightSide, HeroCard.Query condition) => condition.op switch
        {
            OP.gt => leftSide * condition.lsscale > rightSide * condition.rsscale + condition.offset,
            OP.lt => leftSide * condition.lsscale < rightSide * condition.rsscale + condition.offset,
            OP.eq => leftSide * condition.lsscale == rightSide * condition.rsscale + condition.offset,
            OP.ge => leftSide * condition.lsscale >= rightSide * condition.rsscale + condition.offset,
            OP.le => leftSide * condition.lsscale <= rightSide * condition.rsscale + condition.offset,
            _ => throw new ArgumentOutOfRangeException(nameof(condition))
        };

        internal static double ParseAggregate(IEnumerable<PlayField> playFields, AggregateFun fun, By by) => fun switch
        {
            AggregateFun.sum => playFields.Aggregate(0.0, (acc, x) => GetKey(x, by) + acc),
            AggregateFun.min => playFields.Min(f => GetKey(f,by)),
            AggregateFun.max => playFields.Max(f => GetKey(f, by)),
            _=> throw new ArgumentOutOfRangeException(nameof(fun))
        }; 
        // 解析query语句
        internal static IEnumerable<PlayField> ParseSQL(HeroCard.SQL sql, HeroCard triggeredHero, Player currentPlayer, Player counterPlayer) {
            Dictionary<PlayField, IEnumerable<(By by, int value)>> dictSelect = new ();
            var sqlData = GetShape(triggeredHero, sql.from, currentPlayer, counterPlayer);
            if (sql.where != null)
            {
                var condition = sql.where.conditions[0];
                var lsidePlayFields = ParseSQL(condition.ls, triggeredHero, currentPlayer, counterPlayer);
                var rsidePlayFields = condition.rs is not SQL ? ParseSQL(condition.rs, triggeredHero, currentPlayer, counterPlayer) : null;
                var rsideCalc = rsidePlayFields is null ? 0.0 : ParseAggregate(rsidePlayFields, condition.rs.aggregate.fun, condition.rs.aggregate.field[0]);
                return lsidePlayFields.Where(f => ParseOP(GetKey(f, condition.ls.selects[0]), rsideCalc, condition));
            }
            else 
            {
                foreach (PlayField playfield in sqlData) {
                    if (playfield.currentHero is null) continue;
                    if (sql.selects is null)
                        dictSelect.Add(playfield, null);
                    else 
                        dictSelect.Add(playfield, sql.selects.Select(by => (by, GetKey(playfield, by))));
                }
                var sortedDict = sql.orderby.asc is true ? dictSelect.OrderBy(d => GetKey(d.Key, sql.orderby.field)) : dictSelect.OrderByDescending(d => GetKey(d.Key, sql.orderby.field));
                var gettedDict = sql.limit is > 0 ? sortedDict.Take(sql.limit):sortedDict;
                return gettedDict.Select(x => x.Key);
            }
        }
        internal static float GetThreshold(HeroCard referenceHero, ExamType type, float magnitude) {
            return type == ExamType.Magnitude ? magnitude : magnitude * referenceHero.initEnergy;
        }

        // 从shape编译成位置信息
        internal static List<PlayField> GetShape(HeroCard triggeredHero, Shape shape, Player currentPlayer, Player counterPlayer)
        {
            Player ownerPlayer = triggeredHero.currentPosition.ownerPlayer;
            Player oppositePlayer = triggeredHero.currentPosition.ownerPlayer == currentPlayer ? counterPlayer : currentPlayer;
            PlayField.FieldPosition currentPosition = triggeredHero.currentPosition;

            List<PlayField> gettedField = new List<PlayField>();
            switch (shape)
            {
                case Shape.OppositeAll:
                    foreach (PlayField fieldUnit in oppositePlayer.playerField) {
                        gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.OppositeRow:
                    foreach (PlayField fieldUnit in oppositePlayer.playerField) {
                        if (fieldUnit.position.row == currentPosition.row) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.OppositeCol:
                    foreach (PlayField fieldUnit in oppositePlayer.playerField) {
                        if (fieldUnit.position.col == currentPosition.col) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.OppositeCrossShape:
                    foreach (PlayField fieldUnit in oppositePlayer.playerField) {
                        if (fieldUnit.currentHero == null) continue;
                        if ((Math.Abs(fieldUnit.position.col - currentPosition.col) + Math.Abs(fieldUnit.position.row - currentPosition.row)) <= 1) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.OppositeTShape:
                    foreach (PlayField fieldUnit in oppositePlayer.playerField)
                    {
                        if (fieldUnit.currentHero == null) continue;
                        if (fieldUnit.position.row == currentPosition.row && Math.Abs(fieldUnit.position.col - currentPosition.col) <= 1) gettedField.Add(fieldUnit);
                        if (fieldUnit.position.col == currentPosition.col && fieldUnit.position.row > currentPosition.row) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.OppositeNineCeilSquare:
                    foreach (PlayField fieldUnit in oppositePlayer.playerField) {
                        if (Math.Abs(fieldUnit.position.row - currentPosition.row) <= 1 && Math.Abs(fieldUnit.position.col - currentPosition.col) <= 1) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.SelfAll:
                    foreach (PlayField fieldUnit in ownerPlayer.playerField) {
                        gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.SelfCol:
                    foreach (PlayField fieldUnit in ownerPlayer.playerField) {
                        if (fieldUnit.position.col == currentPosition.col) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.SelfCrossShape:
                    foreach (PlayField fieldUnit in ownerPlayer.playerField) {
                        if ((Math.Abs(fieldUnit.position.col - currentPosition.col) + Math.Abs(fieldUnit.position.row - currentPosition.row)) <= 1) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.Self:
                    gettedField.Add(ToolKits.GetPlayFieldByNo(ownerPlayer, currentPosition.FieldNo));
                    break;
                case Shape.SelfNineCeilSquare:
                    foreach (PlayField fieldUnit in ownerPlayer.playerField) {
                        if ((Math.Abs(fieldUnit.position.col - currentPosition.col) <= 1) && (Math.Abs(fieldUnit.position.row - currentPosition.row) <= 1)) gettedField.Add(fieldUnit);
                    }
                    break;
                case Shape.TombOne:
                    break;
                case Shape.All:
                    foreach (PlayField fieldUnit in ownerPlayer.playerField) {
                        gettedField.Add(fieldUnit);
                    }
                    foreach (PlayField fieldUnit in oppositePlayer.playerField) {
                        gettedField.Add(fieldUnit);
                    }
                    break;
                default:
                    break;
            }
            return gettedField;
        }
        internal static List<PlayField> GetQuery(HeroCard referenceHero, HeroCard.SQL sql, Player currentPlayer, Player counterPlayer) {
            return ParseSQL(sql, referenceHero, currentPlayer, counterPlayer).ToList();
        }
        internal static List<PlayField> GetQuery(HeroCard referenceHero, IEnumerable<HeroCard.Query> conditions, Player currentPlayer, Player counterPlayer) {
            List<PlayField> playFields = new List<PlayField>();
            foreach (HeroCard.Query condition in conditions) {
                var lquery = condition.ls;
                var rquery = condition.rs;

                var selectedField = GetShape(referenceHero, lquery.from, currentPlayer, counterPlayer);
            }
            return playFields;
        }
    }
}
