# #449 OnCast/OnTick 重复减益盘点底稿（自动提取，待主对话复核）

> 口径：OnCast 长时长范围减益若与 OnTick 驻留续挂重复，候选移除；Knockback/爆发伤害属一次性硬控爆发，保留。


## Beast

### sprite_039.cs
- 交集状态：poisoned
- OnCast：{'poisoned': '4f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'poisoned': '2f', 'slowness': '1.2f'}

### sprite_042.cs
- 交集状态：slowness
- OnCast：{'weakened': '2f + pCtx.Stage * 0.4f', 'slowness': '2f'}；击退=是；爆发伤害=是
- OnTick：{'slowness': '0.9f'}

### sprite_044.cs
- 交集状态：poisoned
- OnCast：{'poisoned': '3f + pCtx.Stage * 0.5f'}；击退=是；爆发伤害=否
- OnTick：{'poisoned': '1.2f'}

### sprite_047.cs
- 交集状态：burning
- OnCast：{'burning': '2f + pCtx.Stage * 0.4f', 'weakened': '2.5f + pCtx.Stage * 0.5f'}；击退=是；爆发伤害=否
- OnTick：{'burning': '1.2f'}

### sprite_053.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f + pCtx.Stage * 0.5f'}；击退=是；爆发伤害=否
- OnTick：{'slowness': '1f'}

### sprite_056.cs
- 交集状态：slowness
- OnCast：{'stunned': '1.5f', 'slowness': '2f + pCtx.Stage', 'weakened': '2f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1f'}

### sprite_066.cs
- 交集状态：weakened
- OnCast：{'stunned': '1.2f + pCtx.Stage * 0.4f', 'burning': '2f + pCtx.Stage * 0.5f', 'weakened': '3f + pCtx.Stage'}；击退=是；爆发伤害=是
- OnTick：{'weakened': '1.5f'}


## Body

### sprite_074.cs
- 交集状态：poisoned
- OnCast：{'poisoned': '2f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'poisoned': '1f'}

### sprite_087.cs
- 交集状态：burning
- OnCast：{'burning': '2.5f + pCtx.Stage'}；击退=否；爆发伤害=否
- OnTick：{'burning': '1f'}


## Concept

### sprite_364.cs
- 交集状态：weakened
- OnCast：{'stunned': '1.2f + pCtx.Stage * 0.3f', 'weakened': '2.5f'}；击退=是；爆发伤害=否
- OnTick：{'weakened': '1f'}

### sprite_382.cs
- 交集状态：slowness
- OnCast：{'slowness': '3f', 'weakened': '3f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1f'}


## Death

### sprite_270.cs
- 交集状态：burning
- OnCast：{'burning': '4f + pCtx.Stage', 'weakened': '2f'}；击退=否；爆发伤害=否
- OnTick：{'burning': '1.2f'}

### sprite_276.cs
- 交集状态：burning
- OnCast：{'burning': '4f + pCtx.Stage', 'weakened': '3f'}；击退=否；爆发伤害=是
- OnTick：{'burning': '1.2f'}

### sprite_280.cs
- 交集状态：weakened
- OnCast：{'weakened': '5f', 'slowness': '3f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1.2f'}

### sprite_285.cs
- 交集状态：weakened
- OnCast：{'weakened': '4f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1.4f'}

### sprite_289.cs
- 交集状态：weakened
- OnCast：{'weakened': '5f', 'slowness': '3f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1.3f'}

### sprite_291.cs
- 交集状态：weakened
- OnCast：{'weakened': '5f', 'poisoned': '4f', 'slowness': '3f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1.4f'}

### sprite_297.cs
- 交集状态：slowness
- OnCast：{'weakened': '6f', 'slowness': '4f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1.5f'}


## Element

### sprite_001.cs
- 交集状态：burning
- OnCast：{'burning': '3f + pCtx.Stage * 0.5f'}；击退=是；爆发伤害=是
- OnTick：{'burning': '1.2f'}

### sprite_002.cs
- 交集状态：slowness
- OnCast：{'slowness': '2.2f'}；击退=是；爆发伤害=是
- OnTick：{'slowness': '0.8f'}

### sprite_004.cs
- 交集状态：frozen
- OnCast：{'slowness': '2f', 'frozen': '1.4f + chill', 'weakened': '2f'}；击退=否；爆发伤害=是
- OnTick：{'frozen': '1f'}

### sprite_006.cs
- 交集状态：weakened
- OnCast：{'weakened': '2f + near * 2f'}；击退=是；爆发伤害=是
- OnTick：{'weakened': '1.4f'}

### sprite_009.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f'}；击退=是；爆发伤害=否
- OnTick：{'slowness': '0.8f'}

### sprite_010.cs
- 交集状态：slowness, weakened
- OnCast：{'slowness': '2.5f', 'weakened': '2f'}；击退=是；爆发伤害=是
- OnTick：{'slowness': '1.2f', 'weakened': '1.5f'}

### sprite_011.cs
- 交集状态：burning
- OnCast：{'burning': '4f + pCtx.Stage', 'stunned': '1f'}；击退=是；爆发伤害=是
- OnTick：{'burning': '1.4f'}

### sprite_012.cs
- 交集状态：slow
- OnCast：{'slow': '3f', 'weakened': '2f'}；击退=是；爆发伤害=否
- OnTick：{'slow': '1.2f'}

### sprite_013.cs
- 交集状态：burning
- OnCast：{'burning': '3f + pCtx.Stage * 0.5f', 'weakened': '2f'}；击退=是；爆发伤害=是
- OnTick：{'burning': '1.2f'}

### sprite_015.cs
- 交集状态：poisoned, weakened
- OnCast：{'poisoned': '2.5f + taint', 'weakened': '2f', 'slowness': '2f'}；击退=否；爆发伤害=否
- OnTick：{'poisoned': '1.6f', 'weakened': '1.4f'}

### sprite_017.cs
- 交集状态：frozen
- OnCast：{'frozen': '2f + pCtx.Stage * 0.3f', 'slowness': '2f'}；击退=否；爆发伤害=是
- OnTick：{'frozen': '0.9f'}

### sprite_018.cs
- 交集状态：burning, poisoned
- OnCast：{'burning': '3f + pCtx.Stage', 'poisoned': '4f'}；击退=是；爆发伤害=是
- OnTick：{'burning': '1.2f', 'poisoned': '1.6f'}

### sprite_022.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f + pCtx.Stage * 0.4f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '0.8f'}

### sprite_023.cs
- 交集状态：frozen, weakened
- OnCast：{'frozen': '2.5f + pCtx.Stage', 'weakened': '2f'}；击退=否；爆发伤害=是
- OnTick：{'frozen': '1f', 'weakened': '1.4f'}

### sprite_025.cs
- 交集状态：slowness, weakened
- OnCast：{'slowness': '3f', 'weakened': '2.5f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1.2f', 'weakened': '1.5f'}

### sprite_026.cs
- 交集状态：burning
- OnCast：{'burning': '4f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'burning': '1.2f'}

### sprite_027.cs
- 交集状态：stunned, weakened
- OnCast：{'stunned': '1.2f', 'slow': '4f', 'weakened': '2f'}；击退=否；爆发伤害=是
- OnTick：{'stunned': '0.9f', 'weakened': '1.2f'}

### sprite_028.cs
- 交集状态：burning
- OnCast：{'burning': '4f + pCtx.Stage', 'slowness': '2.5f', 'weakened': '3f'}；击退=是；爆发伤害=是
- OnTick：{'burning': '1.4f'}

### sprite_030.cs
- 交集状态：burning
- OnCast：{'burning': '3f + pCtx.Stage', 'slowness': '2f'}；击退=是；爆发伤害=是
- OnTick：{'burning': '1.4f'}

### sprite_031.cs
- 交集状态：frozen
- OnCast：{'frozen': '1.6f + pCtx.Stage * 0.3f', 'slow': '4f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1.5f', 'frozen': '1.1f'}

### sprite_033.cs
- 交集状态：weakened
- OnCast：{'weakened': '4.5f', 'slow': '3f'}；击退=否；爆发伤害=是
- OnTick：{'weakened': '1.4f'}


## Fate

### sprite_314.cs
- 交集状态：weakened
- OnCast：{'weakened': '4f + deep * 3f', 'poisoned': '3f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1f'}


## Life

### sprite_239.cs
- 交集状态：poisoned
- OnCast：{'poisoned': '3f + pCtx.Stage', 'slowness': '1.8f + pCtx.Stage * 0.4f'}；击退=否；爆发伤害=否
- OnTick：{'poisoned': '1.2f'}

### sprite_240.cs
- 交集状态：weakened
- OnCast：{'weakened': '2f + pCtx.Stage * 0.5f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1f'}

### sprite_251.cs
- 交集状态：slowness
- OnCast：{'slowness': '2.4f', 'stunned': '1f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1.2f'}

### sprite_253.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1.2f', 'poisoned': '1f'}

### sprite_257.cs
- 交集状态：slowness, weakened
- OnCast：{'slowness': '2.4f + pCtx.Stage * 0.4f', 'weakened': '1.8f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1.2f', 'weakened': '1f'}


## Machine

### sprite_335.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '0.9f'}

### sprite_342.cs
- 交集状态：slowness
- OnCast：{'stunned': '1f', 'slowness': '2.4f'}；击退=是；爆发伤害=否
- OnTick：{'slowness': '0.9f'}

### sprite_355.cs
- 交集状态：burning
- OnCast：{'burning': '3f'}；击退=否；爆发伤害=是
- OnTick：{'burning': '1.5f'}

### sprite_356.cs
- 交集状态：stunned
- OnCast：{'stunned': '1.2f'}；击退=是；爆发伤害=否
- OnTick：{'stunned': '0.6f'}


## Mind

### sprite_138.cs
- 交集状态：stunned, weakened
- OnCast：{'stunned': '1.1f + pCtx.Stage * 0.2f', 'weakened': '3f + pCtx.Stage', 'slowness': '3.5f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '0.9f', 'stunned': '0.6f'}

### sprite_147.cs
- 交集状态：rage
- OnCast：{'rage': '3.5f + pCtx.Stage', 'weakened': '2.5f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'rage': '0.9f'}

### sprite_154.cs
- 交集状态：slowness, stunned
- OnCast：{'stunned': '1.4f + pCtx.Stage * 0.4f', 'weakened': '2.5f + pCtx.Stage', 'slowness': '3f'}；击退=是；爆发伤害=是
- OnTick：{'stunned': '0.8f', 'slowness': '1.2f'}

### sprite_155.cs
- 交集状态：stunned
- OnCast：{'stunned': '(2.4f + pCtx.Stage * 0.6f', 'weakened': '3f + pCtx.Stage', 'slowness': '3.5f'}；击退=否；爆发伤害=是
- OnTick：{'stunned': '0.9f'}

### sprite_156.cs
- 交集状态：weakened
- OnCast：{'stunned': '(1.2f + pCtx.Stage * 0.4f', 'weakened': '3f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'weakened': '0.9f', 'slowness': '1f'}

### sprite_162.cs
- 交集状态：slowness, stunned
- OnCast：{'stunned': '(2f + pCtx.Stage * 0.6f', 'weakened': '3f + pCtx.Stage * 0.8f', 'slowness': '3.5f'}；击退=否；爆发伤害=是
- OnTick：{'stunned': '0.8f', 'slowness': '1.2f'}

### sprite_164.cs
- 交集状态：slowness
- OnCast：{'weakened': '(4f + pCtx.Stage', 'stunned': '1.2f + pCtx.Stage * 0.3f', 'slowness': '3.5f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1f'}

### sprite_165.cs
- 交集状态：stunned
- OnCast：{'stunned': '(1.3f + pCtx.Stage * 0.4f', 'weakened': '2f + pCtx.Stage', 'slowness': '3f', 'frozen': '1.1f'}；击退=否；爆发伤害=否
- OnTick：{'stunned': '0.7f'}


## Perception

### sprite_102.cs
- 交集状态：slow
- OnCast：{'slow': '2.5f + pCtx.Stage * 0.4f', 'poisoned': '2.5f'}；击退=否；爆发伤害=是
- OnTick：{'slow': '1.2f'}

### sprite_106.cs
- 交集状态：weakened
- OnCast：{'weakened': '3.5f + pCtx.Stage * 0.4f', 'stunned': '1.4f'}；击退=否；爆发伤害=是
- OnTick：{'weakened': '1f'}

### sprite_113.cs
- 交集状态：slowness
- OnCast：{'slowness': '2.5f', 'stunned': '1.4f + pCtx.Stage * 0.3f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1f'}

### sprite_116.cs
- 交集状态：weakened
- OnCast：{'weakened': '2f', 'slowness': '3f'}；击退=否；爆发伤害=是
- OnTick：{'weakened': '0.8f'}

### sprite_119.cs
- 交集状态：slowness
- OnCast：{'slowness': '3f', 'weakened': '2.5f + pCtx.Stage * 0.5f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1f'}

### sprite_126.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f + pCtx.Stage * 0.4f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1f'}

### sprite_129.cs
- 交集状态：slowness
- OnCast：{'stunned': '1.6f + pCtx.Stage * 0.3f', 'frozen': '1.2f', 'slowness': '3f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1.2f'}

### sprite_131.cs
- 交集状态：weakened
- OnCast：{'stunned': '1f + pCtx.Stage * 0.35f', 'weakened': '4f'}；击退=否；爆发伤害=是
- OnTick：{'weakened': '0.8f'}


## Space

### sprite_171.cs
- 交集状态：stunned
- OnCast：{'stunned': '1.8f + pCtx.Stage * 0.4f', 'slowness': '2.5f'}；击退=是；爆发伤害=是
- OnTick：{'stunned': '0.8f'}

### sprite_173.cs
- 交集状态：stunned
- OnCast：{'stunned': '1.5f + pCtx.Stage * 0.4f', 'frozen': '1f'}；击退=是；爆发伤害=是
- OnTick：{'stunned': '0.8f'}

### sprite_179.cs
- 交集状态：slowness
- OnCast：{'slowness': '3f', 'stunned': '1f'}；击退=是；爆发伤害=是
- OnTick：{'slowness': '1f'}

### sprite_187.cs
- 交集状态：stunned
- OnCast：{'stunned': '1.2f + pCtx.Stage * 0.3f', 'slowness': '2.6f'}；击退=是；爆发伤害=是
- OnTick：{'stunned': '0.8f'}

### sprite_192.cs
- 交集状态：stunned
- OnCast：{'stunned': '1.6f + pCtx.Stage * 0.3f', 'frozen': '1.2f'}；击退=是；爆发伤害=是
- OnTick：{'stunned': '0.8f', 'slowness': '1f'}

### sprite_196.cs
- 交集状态：slowness
- OnCast：{'slowness': '2.5f', 'stunned': '1f'}；击退=是；爆发伤害=否
- OnTick：{'slowness': '1f'}

### sprite_197.cs
- 交集状态：stunned
- OnCast：{'stunned': '1.2f + pCtx.Stage * 0.3f', 'frozen': '1f'}；击退=是；爆发伤害=否
- OnTick：{'stunned': '0.9f'}

### sprite_198.cs
- 交集状态：stunned
- OnCast：{'stunned': '2.2f', 'slowness': '3.5f'}；击退=是；爆发伤害=否
- OnTick：{'stunned': '0.8f'}


## Time

### sprite_199.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f + pCtx.Stage * 0.4f'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1f + pCtx.Stage * 0.2f'}

### sprite_205.cs
- 交集状态：frozen
- OnCast：{'frozen': '1.2f + pCtx.Stage * 0.2f', 'slowness': '2.5f', 'stunned': '1.2f'}；击退=否；爆发伤害=否
- OnTick：{'frozen': '1f'}

### sprite_208.cs
- 交集状态：slowness
- OnCast：{'stunned': '1.4f + pCtx.Stage * 0.4f', 'slowness': '3f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'slowness': '1f'}

### sprite_212.cs
- 交集状态：stunned
- OnCast：{'stunned': '2f + pCtx.Stage * 0.5f', 'slowness': '3f + pCtx.Stage * 0.5f'}；击退=否；爆发伤害=是
- OnTick：{'stunned': '0.8f'}

### sprite_216.cs
- 交集状态：weakened
- OnCast：{'weakened': '5f + pCtx.Stage * 1.2f', 'poisoned': '3.5f + pCtx.Stage * 0.8f'}；击退=否；爆发伤害=否
- OnTick：{'weakened': '1.2f'}

### sprite_217.cs
- 交集状态：frozen, slowness
- OnCast：{'frozen': '1.2f + pCtx.Stage * 0.2f', 'slowness': '2f', 'stunned': '1.2f'}；击退=否；爆发伤害=否
- OnTick：{'frozen': '0.9f', 'slowness': '1.2f'}

### sprite_222.cs
- 交集状态：burning, weakened
- OnCast：{'weakened': '4f + pCtx.Stage * 0.8f', 'burning': '5f + pCtx.Stage'}；击退=否；爆发伤害=是
- OnTick：{'burning': '1f', 'weakened': '1f'}

### sprite_224.cs
- 交集状态：weakened
- OnCast：{'weakened': '4f + pCtx.Stage * 1.2f', 'slowness': '3f + pCtx.Stage * 0.5f'}；击退=否；爆发伤害=是
- OnTick：{'weakened': '1.2f + pCtx.Stage * 0.1f'}

### sprite_226.cs
- 交集状态：slowness
- OnCast：{'slowness': '2f + pCtx.Stage * 0.4f'}；击退=否；爆发伤害=否
- OnTick：{'slowness': '1f + pCtx.Stage * 0.1f'}
